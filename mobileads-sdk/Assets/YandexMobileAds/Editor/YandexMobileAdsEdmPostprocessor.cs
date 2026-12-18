using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;

namespace YandexAdsEditor
{
    [InitializeOnLoad]
    public sealed class YandexMobileAdsEdmPostprocessor : IPreprocessBuildWithReport
    {
        private const string RestorePath = "Library/YandexMobileAdsEdmRestore.txt";

        static YandexMobileAdsEdmPostprocessor()
        {
            // Recover from interrupted exports, including an editor restart.
            EditorApplication.update += RestoreAfterBuild;
        }

        public int callbackOrder { get { return 0; } }

        private static Type ResolverType()
        {
            return AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType("Google.IOSResolver"))
                .FirstOrDefault(type => type != null);
        }

        private static bool ResolverFlag(Type resolver, string name)
        {
            var property = resolver.GetProperty(name, BindingFlags.Public | BindingFlags.Static);
            return property != null && property.CanRead && property.PropertyType == typeof(bool) && (bool)property.GetValue(null, null);
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;
            RestoreDependencyManagerSettings();
            var resolver = ResolverType();
            if (resolver == null)
                throw new BuildFailedException("Install External Dependency Manager for Unity (EDM4U) to resolve Yandex Mobile Ads iOS dependencies.");
            if (!ResolverFlag(resolver, "Enabled"))
                throw new BuildFailedException("EDM4U iOS Resolver is unavailable. Install Unity iOS Build Support and a compatible EDM4U before exporting.");
            if (!ResolverFlag(resolver, "SwiftPackageManagerEnabled"))
                throw new BuildFailedException("Enable Swift Package Manager Integration in the EDM iOS Resolver settings. " +
                    "Yandex Mobile Ads requires Unity 2021.3+ and a resolver with Swift package support.");
#if UNITY_IOS && UNITY_2021_3_OR_NEWER
            var product = resolver.Assembly.GetType("Google.SwiftPackage");
            if (!SupportsSpmProjectApi(typeof(UnityEditor.iOS.Xcode.PBXProject)) || product == null ||
                product.GetProperty("TargetName") == null || product.GetProperty("TargetsMain") == null ||
                product.GetProperty("TargetsFramework") == null)
                throw new BuildFailedException("Update Unity iOS Build Support and EDM to resolve Swift packages with target selection.");
            try
            {
                YandexMobileAdsIosDependencyPolicy.Validate(ImportedDependencyFiles());
            }
            catch (Exception exception)
            {
                throw new BuildFailedException("Yandex Mobile Ads iOS dependency validation failed: " + exception.Message);
            }
#else
            throw new BuildFailedException("Yandex Mobile Ads iOS export requires Unity 2021.3 or later with iOS Build Support.");
#endif
        }

        // EDM4U 1.2.190 and Unity EDM 2.1.1 gate their XML refresh (10) on this preference,
        // even for Swift packages. Disable it immediately after refresh, before tool installation (20).
        [PostProcessBuild(9)]
        public static void PrepareEdmRefresh(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
                return;
            var resolver = ResolverType();
            var method = IntegrationMethod(resolver);
            var original = method.GetValue(null, null).ToString();
            var empty = resolver.GetProperty("AllowEmptyPodfileGeneration", BindingFlags.Public | BindingFlags.Static);
            var disableEmpty = empty != null && empty.CanWrite && (bool)empty.GetValue(null, null);

            // Commit the project-local backup before changing either persistent EDM preference.
            File.WriteAllLines(RestorePath + ".tmp", new[] { original, disableEmpty.ToString() });
            File.Move(RestorePath + ".tmp", RestorePath);
            EditorApplication.update -= RestoreAfterBuild;
            EditorApplication.update += RestoreAfterBuild;
            if (original == "None")
                method.SetValue(null, Enum.Parse(method.PropertyType, "Project"), null);
            if (disableEmpty)
                empty.SetValue(null, false, null);
        }

        private static PropertyInfo IntegrationMethod(Type resolver)
        {
            var method = resolver.GetProperty("CocoapodsIntegrationMethodPref", BindingFlags.Public | BindingFlags.Static);
            if (method == null || !method.CanRead || !method.CanWrite || !method.PropertyType.IsEnum)
                throw new BuildFailedException("Update the EDM iOS Resolver to a version with Swift package support.");
            return method;
        }

        [PostProcessBuild(11)]
        public static void FinishEdmRefresh(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
                return;
            var method = IntegrationMethod(ResolverType());
            method.SetValue(null, Enum.Parse(method.PropertyType, "None"), null);
        }

        private static System.Collections.Generic.IEnumerable<string> ImportedDependencyFiles()
        {
            return AssetDatabase.GetAllAssetPaths()
                .Where(path => path.EndsWith("Dependencies.xml", StringComparison.Ordinal) &&
                    path.Contains("/Editor/"))
                .Select(DependencyFilePath).Where(path => path != null && File.Exists(path)).Distinct();
        }

        private static string DependencyFilePath(string assetPath)
        {
            if (!assetPath.StartsWith("Packages/", StringComparison.Ordinal))
                return assetPath;
            // Resolve only imported assets; Samples~ and Documentation~ are not dependencies.
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(assetPath);
            return package == null ? null : Path.Combine(package.resolvedPath,
                assetPath.Substring(package.assetPath.Length + 1));
        }

        internal static bool SupportsSpmProjectApi(Type projectType)
        {
            var versionArguments = new[] { typeof(string), typeof(string) };
            return new[] { "AddRemotePackageReferenceAtVersion", "AddRemotePackageReferenceAtVersionUpToNextMinor",
                "AddRemotePackageReferenceAtVersionUpToNextMajor" }.All(name => projectType.GetMethod(name, versionArguments) != null) &&
                projectType.GetMethod("AddRemotePackageFrameworkToProject", new[] { typeof(string), typeof(string), typeof(string), typeof(bool) }) != null;
        }

        // EDM attaches SPM products at order 35 using Unity's target lookup APIs.
        [PostProcessBuild(34)]
        public static void ValidateSpmTargets(BuildTarget target, string path)
        {
#if UNITY_IOS && UNITY_2021_3_OR_NEWER
            if (target != BuildTarget.iOS)
                return;
            var project = new UnityEditor.iOS.Xcode.PBXProject();
            project.ReadFromFile(UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path));
            RequireEdmTargets(project);
#endif
        }

#if UNITY_IOS && UNITY_2021_3_OR_NEWER
        internal static void RequireEdmTargets(UnityEditor.iOS.Xcode.PBXProject project)
        {
            if (string.IsNullOrEmpty(project.GetUnityFrameworkTargetGuid()) || string.IsNullOrEmpty(project.GetUnityMainTargetGuid()))
                throw new BuildFailedException("EDM4U cannot identify both Unity targets in the exported Xcode project. " +
                    "Export to a clean directory and run custom target-renaming callbacks after the Yandex postprocessor " +
                    "(callback order greater than 1000), so EDM can attach the SPM dependencies first.");
        }
#endif

        private static void RestoreAfterBuild()
        {
            if (!BuildPipeline.isBuildingPlayer)
                RestoreDependencyManagerSettings();
        }

        public static void RestoreDependencyManagerSettings()
        {
            if (!File.Exists(RestorePath))
            {
                EditorApplication.update -= RestoreAfterBuild;
                return;
            }
            var saved = File.ReadAllLines(RestorePath);
            if (saved.Length != 2)
                throw new BuildFailedException("Invalid EDM preference backup in " + RestorePath);
            var resolver = ResolverType();
            if (resolver == null)
                return;
            var method = IntegrationMethod(resolver);
            method.SetValue(null, Enum.Parse(method.PropertyType, saved[0]), null);
            if (bool.Parse(saved[1]))
                resolver.GetProperty("AllowEmptyPodfileGeneration").SetValue(null, true, null);
            File.Delete(RestorePath);
            EditorApplication.update -= RestoreAfterBuild;
        }

        // Detect pods added programmatically after the XML preflight, before EDM installs them at 50.
        [PostProcessBuild(45)]
        public static void ValidateGeneratedPodfile(BuildTarget target, string path)
        {
            if (target == BuildTarget.iOS && File.Exists(Path.Combine(path, "Podfile")))
                throw new BuildFailedException("Unexpected Podfile. Export to a clean directory and update any plugin " +
                    "that registers pods during the build to use Swift packages.");
        }

#if UNITY_IOS && UNITY_2021_3_OR_NEWER
        private static void CopySwiftPackageResources(UnityEditor.iOS.Xcode.PBXProject project, string buildPath)
        {
            // Unity loads UnityFramework dynamically, so Xcode does not propagate its SPM
            // resource bundles to the app. Discover them after the dependencies are built,
            // without linking static SDK products into the application a second time.
            const string scriptName = "yandex_mobileads_copy_spm_resources.sh";
            var assetPath = AssetDatabase.GetAllAssetPaths().SingleOrDefault(asset =>
                asset.EndsWith("/YandexMobileAds/Editor/" + scriptName, StringComparison.Ordinal));
            var sourcePath = assetPath == null ? null : DependencyFilePath(assetPath);
            if (sourcePath == null || !File.Exists(sourcePath))
                throw new BuildFailedException("Yandex Mobile Ads resource copy script is missing. Reimport the complete SDK package.");
            File.Copy(sourcePath, Path.Combine(buildPath, scriptName), true);
            const string script = "/bin/sh \"${PROJECT_DIR}/yandex_mobileads_copy_spm_resources.sh\"";
            var main = project.GetUnityMainTargetGuid();
            const string phase = "[Yandex Mobile Ads] Copy Swift Package Resources";
            if (string.IsNullOrEmpty(project.GetShellScriptBuildPhaseForTarget(main, phase, "/bin/sh", script)))
                project.AddShellScriptBuildPhase(main, phase, "/bin/sh", script);
            // The bundle names are determined by the resolved packages at Xcode build time.
            project.SetBuildProperty(main, "ENABLE_USER_SCRIPT_SANDBOXING", "NO");
        }

#endif

        [PostProcessBuild(1000)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
                return;
            try
            {
#if UNITY_IOS && UNITY_2021_3_OR_NEWER
                var projectPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
                var project = new UnityEditor.iOS.Xcode.PBXProject();
                var contents = File.ReadAllText(projectPath);
                if (!Regex.IsMatch(contents, @"\bproductName\s*=\s*""?(Yandex|YX)MobileAds(Mediation)?""?\s*;"))
                    throw new BuildFailedException("EDM did not add the Yandex Mobile Ads Swift product. Check the iOS Resolver settings and re-export.");
                project.ReadFromString(contents);
                RequireEdmTargets(project);
                CopySwiftPackageResources(project, path);
                var framework = project.GetUnityFrameworkTargetGuid();
                var main = project.GetUnityMainTargetGuid();
                project.UpdateBuildProperty(framework, "OTHER_LDFLAGS", new[] { "$(inherited)", "-ObjC" }, new string[0]);
                project.SetBuildProperty(framework, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
                project.SetBuildProperty(main, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
                project.WriteToFile(projectPath);
#endif
            }
            finally { RestoreDependencyManagerSettings(); }
        }
    }
}

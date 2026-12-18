#if UNITY_IOS
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace YandexAdsEditor
{
    public static class AppLovinMobileAdsPostprocessor
    {
        [PostProcessBuild(1000)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
                return;

            var projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            var contents = File.ReadAllText(projectPath);
            if (!Regex.IsMatch(contents, @"\bproductName\s*=\s*""?(Yandex|YX)MobileAdsAppLovinAdapters""?\s*;"))
                throw new BuildFailedException("Enable Swift Package Manager in the EDM iOS Resolver and update the AppLovin MAX Unity plugin.");
#if UNITY_2021_3_OR_NEWER
            // The core SDK and the standalone AdMob adapter already configure UnityFramework
            // and copy the resources into the app when either is installed.
            if (AppDomain.CurrentDomain.GetAssemblies().Any(assembly =>
                assembly.GetType("YandexAdsEditor.YandexMobileAdsEdmPostprocessor") != null ||
                assembly.GetType("YandexAdsEditor.YandexAdMobSpmPostprocessor") != null))
                return;

            project.ReadFromString(contents);
            var main = project.GetUnityMainTargetGuid();
            var framework = project.GetUnityFrameworkTargetGuid();
            if (string.IsNullOrEmpty(main) || string.IsNullOrEmpty(framework))
                throw new BuildFailedException("Cannot find both Unity targets for the Yandex AppLovin MAX adapter.");

            const string scriptName = "yandex_max_copy_spm_resources.sh";
            var asset = AssetDatabase.GetAllAssetPaths().SingleOrDefault(candidate =>
                candidate.EndsWith("/YandexMobileAds/Editor/" + scriptName, StringComparison.Ordinal));
            if (asset == null)
                throw new BuildFailedException("Reimport the complete Yandex MAX adapter to restore the resource copy script.");
            if (asset.StartsWith("Packages/", StringComparison.Ordinal))
            {
                var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(asset);
                asset = Path.Combine(package.resolvedPath, asset.Substring(package.assetPath.Length + 1));
            }
            // Use the same exported phase as the core SDK when appending to an existing project.
            File.Copy(asset, Path.Combine(path, "yandex_mobileads_copy_spm_resources.sh"), true);

            const string phase = "[Yandex Mobile Ads] Copy Swift Package Resources";
            const string script = "/bin/sh \"${PROJECT_DIR}/yandex_mobileads_copy_spm_resources.sh\"";
            if (string.IsNullOrEmpty(project.GetShellScriptBuildPhaseForTarget(main, phase, "/bin/sh", script)))
                project.AddShellScriptBuildPhase(main, phase, "/bin/sh", script);
            project.SetBuildProperty(main, "ENABLE_USER_SCRIPT_SANDBOXING", "NO");
            project.SetBuildProperty(main, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
            project.SetBuildProperty(framework, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
            project.UpdateBuildProperty(framework, "OTHER_LDFLAGS", new[] { "$(inherited)", "-ObjC" }, new string[0]);
            project.WriteToFile(projectPath);
#else
            throw new BuildFailedException("The Yandex AppLovin MAX adapter requires Unity 2021.3 or later on iOS.");
#endif
        }
    }
}
#endif

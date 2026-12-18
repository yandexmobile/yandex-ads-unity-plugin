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
    public static class YandexAdMobSpmPostprocessor
    {
        // The adapter can be installed without the Yandex Unity SDK.
        [PostProcessBuild(39)]
        public static void ValidateSwiftProduct(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
                return;
            var project = File.ReadAllText(PBXProject.GetPBXProjectPath(path));
            if (!Regex.IsMatch(project, @"\bproductName\s*=\s*""?(Yandex|YX)MobileAdsAdMobAdapters""?\s*;"))
                throw new BuildFailedException("Enable Swift Package Manager in the EDM iOS Resolver and update Google Mobile Ads to 11.7.0 or later.");
        }

#if UNITY_2021_3_OR_NEWER
        [PostProcessBuild(1000)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS || AppDomain.CurrentDomain.GetAssemblies().Any(assembly =>
                assembly.GetType("YandexAdsEditor.YandexMobileAdsEdmPostprocessor") != null))
                return;

            const string scriptName = "yandex_admob_copy_spm_resources.sh";
            var asset = AssetDatabase.GetAllAssetPaths().SingleOrDefault(candidate =>
                candidate.EndsWith("/YandexMobileAds/Editor/" + scriptName, StringComparison.Ordinal));
            if (asset == null)
                throw new BuildFailedException("Reimport the complete Yandex AdMob adapter to restore the resource copy script.");
            if (asset.StartsWith("Packages/", StringComparison.Ordinal))
            {
                var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(asset);
                asset = Path.Combine(package.resolvedPath, asset.Substring(package.assetPath.Length + 1));
            }
            // Use the same exported phase as the core SDK when appending to an existing project.
            File.Copy(asset, Path.Combine(path, "yandex_mobileads_copy_spm_resources.sh"), true);

            var projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var main = project.GetUnityMainTargetGuid();
            var framework = project.GetUnityFrameworkTargetGuid();
            const string phase = "[Yandex Mobile Ads] Copy Swift Package Resources";
            const string script = "/bin/sh \"${PROJECT_DIR}/yandex_mobileads_copy_spm_resources.sh\"";
            if (string.IsNullOrEmpty(project.GetShellScriptBuildPhaseForTarget(main, phase, "/bin/sh", script)))
                project.AddShellScriptBuildPhase(main, phase, "/bin/sh", script);
            project.SetBuildProperty(main, "ENABLE_USER_SCRIPT_SANDBOXING", "NO");
            project.SetBuildProperty(main, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
            project.SetBuildProperty(framework, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
            project.UpdateBuildProperty(framework, "OTHER_LDFLAGS", new[] { "$(inherited)", "-ObjC" }, new string[0]);
            project.WriteToFile(projectPath);
        }
#endif
    }
}
#endif

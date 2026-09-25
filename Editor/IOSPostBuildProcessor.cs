#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Prepares the generated Xcode project for App Store upload: app category, export compliance,
    /// tracking usage description, extra frameworks and alpha-free app icons (see <see cref="HephaestusBuildSettings"/>).
    /// Runs after other post-processors so their changes to Info.plist are kept.
    /// </summary>
    public class IOSPostBuildProcessor : IPostprocessBuildWithReport
    {
        private const string EncryptionKey = "ITSAppUsesNonExemptEncryption";
        private const string TrackingKey = "NSUserTrackingUsageDescription";

        public int callbackOrder => 999;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
            {
                return;
            }

            var settings = HephaestusBuildSettings.Load();
            var pathToBuiltProject = report.summary.outputPath;

            Debug.Log("📦 Post-processing the iOS Xcode project...");

            UpdateXcodeProject(settings, pathToBuiltProject);
            UpdateInfoPlist(settings, pathToBuiltProject);

            if (settings.FlattenAppIcons)
            {
                AppIconFlattener.Flatten(pathToBuiltProject, settings.IconBackgroundColor);
            }
        }

        private static void UpdateXcodeProject(HephaestusBuildSettings settings, string pathToBuiltProject)
        {
            var projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);

            var mainTargetGuid = project.GetUnityMainTargetGuid();
            project.SetBuildProperty(mainTargetGuid, "ASSETCATALOG_COMPILER_APPICON_NAME", "AppIcon");

            var category = settings.AppCategory.ToIdentifier();
            if (category != null)
            {
                project.SetBuildProperty(mainTargetGuid, "APP_CATEGORY_TYPE", category);
                Debug.Log($"✅ App category set to {category}");
            }

            // Native plugins compile into UnityFramework, so their system frameworks are linked there.
            var frameworkTargetGuid = project.GetUnityFrameworkTargetGuid();
            foreach (var framework in settings.Frameworks)
            {
                if (string.IsNullOrWhiteSpace(framework))
                {
                    continue;
                }

                var name = framework.Trim();
                if (!name.EndsWith(".framework"))
                {
                    name += ".framework";
                }

                project.AddFrameworkToProject(frameworkTargetGuid, name, weak: false);
                Debug.Log($"✅ Linked {name} into UnityFramework");
            }

            project.WriteToFile(projectPath);
        }

        private static void UpdateInfoPlist(HephaestusBuildSettings settings, string pathToBuiltProject)
        {
            var plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            var root = plist.root;

            if (!root.values.ContainsKey(EncryptionKey))
            {
                root.SetBoolean(EncryptionKey, settings.UsesNonExemptEncryption);
                Debug.Log($"✅ Info.plist: {EncryptionKey} = {(settings.UsesNonExemptEncryption ? "YES" : "NO")}");
            }

            if (!string.IsNullOrWhiteSpace(settings.UserTrackingUsageDescription) && !root.values.ContainsKey(TrackingKey))
            {
                root.SetString(TrackingKey, settings.UserTrackingUsageDescription);
                Debug.Log($"✅ Info.plist: {TrackingKey} = {settings.UserTrackingUsageDescription}");
            }

            plist.WriteToFile(plistPath);
        }
    }
}
#endif

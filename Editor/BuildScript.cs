using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Builds the player for iOS, Android, macOS and Windows into &lt;project&gt;/Build/&lt;platform&gt;.
    /// The parameterless methods are the entry points for CI, e.g.
    /// <c>Unity -batchmode -quit -buildTarget iOS -executeMethod WTFGames.Hephaestus.BuildSystem.Editor.BuildScript.BuildIOS</c>.
    /// </summary>
    public static class BuildScript
    {
        public const string KeystorePasswordVariable = "ANDROID_KEYSTORE_PASSWORD";
        public const string KeyAliasPasswordVariable = "ANDROID_KEYALIAS_PASSWORD";

        public static void BuildIOS() => Build(BuildPlatform.IOS);

        /// <summary>
        /// iOS build that appends into the existing Xcode project: faster, but only safe when the previous
        /// build is known to be good. Use the clean build when frameworks are missing or linking fails.
        /// </summary>
        public static void BuildIOSAppend() => Build(BuildPlatform.IOS, cleanOutput: false);

        public static void BuildAndroid() => Build(BuildPlatform.Android);

        public static void BuildMacOS() => Build(BuildPlatform.MacOS);

        public static void BuildWindows() => Build(BuildPlatform.Windows);

        /// <param name="platform">Platform to build for; it must be the active build target.</param>
        /// <param name="cleanOutput">Whether to delete the platform folder first; null uses the settings asset.</param>
        public static void Build(BuildPlatform platform, bool? cleanOutput = null)
        {
            var target = ToBuildTarget(platform);
            var targetGroup = BuildPipeline.GetBuildTargetGroup(target);

            if (!BuildPipeline.IsBuildTargetSupported(targetGroup, target))
            {
                Fail($"{platform} build support is not installed. Add the module in Unity Hub.");
                return;
            }

            if (!EnsureActiveBuildTarget(platform, targetGroup, target))
            {
                return;
            }

            var settings = HephaestusBuildSettings.Load();

            var outputDirectory = GetOutputDirectory(settings, platform);
            PrepareOutputDirectory(outputDirectory, cleanOutput ?? settings.CleanOutput);

            if (platform == BuildPlatform.Android && !PrepareAndroid(settings))
            {
                return;
            }

            if (!AddressablesBuilder.Build(settings.Addressables))
            {
                Fail($"{platform} build stopped because the Addressables build failed.");
                return;
            }

            var locationPathName = GetLocationPathName(settings, platform, outputDirectory);
            var options = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                targetGroup = targetGroup,
                target = target,
                locationPathName = locationPathName,
                options = BuildOptions.DetailedBuildReport
            };

            Debug.Log($"📦 Building {platform} to {locationPathName}");
            var report = BuildPipeline.BuildPlayer(options);
            HandleBuildResult(platform, report.summary, locationPathName);
        }

        private static BuildTarget ToBuildTarget(BuildPlatform platform)
        {
            switch (platform)
            {
                case BuildPlatform.IOS: return BuildTarget.iOS;
                case BuildPlatform.Android: return BuildTarget.Android;
                case BuildPlatform.MacOS: return BuildTarget.StandaloneOSX;
                case BuildPlatform.Windows: return BuildTarget.StandaloneWindows64;
                default: throw new ArgumentOutOfRangeException(nameof(platform), platform, null);
            }
        }

        /// <summary>
        /// The platform must be the active build target: the iOS post-processor and the Android settings are
        /// compiled only for their own target, and Addressables build content for the active target.
        /// Switching recompiles scripts, so the build is started again after the switch rather than continued.
        /// </summary>
        private static bool EnsureActiveBuildTarget(BuildPlatform platform, BuildTargetGroup targetGroup, BuildTarget target)
        {
            if (EditorUserBuildSettings.activeBuildTarget == target)
            {
                return true;
            }

            if (Application.isBatchMode)
            {
                Fail($"The active build target is {EditorUserBuildSettings.activeBuildTarget}, not {target}. " +
                     $"Start Unity with -buildTarget {GetCommandLineTargetName(platform)}.");
                return false;
            }

            var message = $"The active platform is {EditorUserBuildSettings.activeBuildTarget}. " +
                          $"Switch to {platform}? Run the build again once scripts have recompiled.";
            if (EditorUtility.DisplayDialog("Hephaestus Build", message, "Switch", "Cancel"))
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(targetGroup, target);
            }

            return false;
        }

        private static string GetCommandLineTargetName(BuildPlatform platform)
        {
            switch (platform)
            {
                case BuildPlatform.IOS: return "iOS";
                case BuildPlatform.Android: return "Android";
                case BuildPlatform.MacOS: return "OSXUniversal";
                case BuildPlatform.Windows: return "Win64";
                default: throw new ArgumentOutOfRangeException(nameof(platform), platform, null);
            }
        }

        private static string GetOutputDirectory(HephaestusBuildSettings settings, BuildPlatform platform)
        {
            var projectRoot = Path.GetDirectoryName(Application.dataPath);
            return Path.GetFullPath(Path.Combine(projectRoot, settings.OutputDirectory, GetPlatformFolderName(platform)));
        }

        private static string GetPlatformFolderName(BuildPlatform platform)
        {
            switch (platform)
            {
                case BuildPlatform.IOS: return "iOS";
                case BuildPlatform.Android: return "Android";
                case BuildPlatform.MacOS: return "macOS";
                case BuildPlatform.Windows: return "Windows";
                default: throw new ArgumentOutOfRangeException(nameof(platform), platform, null);
            }
        }

        private static void PrepareOutputDirectory(string outputDirectory, bool clean)
        {
            if (clean && Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
                Debug.Log($"🧹 Cleaned the previous build at {outputDirectory}");
            }

            Directory.CreateDirectory(outputDirectory);
        }

        /// <summary>
        /// iOS builds into the folder itself (the Xcode project); the other platforms build a file inside it.
        /// </summary>
        private static string GetLocationPathName(HephaestusBuildSettings settings, BuildPlatform platform, string outputDirectory)
        {
            var productName = GetFileSafeProductName();
            switch (platform)
            {
                case BuildPlatform.IOS:
                    return outputDirectory;
                case BuildPlatform.Android:
                    var extension = settings.BuildAppBundle ? "aab" : "apk";
                    return Path.Combine(outputDirectory, $"{productName.ToLowerInvariant()}.{extension}");
                case BuildPlatform.MacOS:
                    return Path.Combine(outputDirectory, $"{productName}.app");
                case BuildPlatform.Windows:
                    return Path.Combine(outputDirectory, $"{productName}.exe");
                default:
                    throw new ArgumentOutOfRangeException(nameof(platform), platform, null);
            }
        }

        private static string GetFileSafeProductName()
        {
            var invalid = Path.GetInvalidFileNameChars();
            var name = new string(PlayerSettings.productName.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
            return string.IsNullOrEmpty(name) ? "Game" : name;
        }

        /// <summary>
        /// Keystore passwords come from the ANDROID_KEYSTORE_PASSWORD and ANDROID_KEYALIAS_PASSWORD environment
        /// variables, so they never end up in ProjectSettings. Passwords typed into Player Settings during the
        /// session are used when the variables are not set.
        /// </summary>
        private static bool PrepareAndroid(HephaestusBuildSettings settings)
        {
            var keystorePassword = Environment.GetEnvironmentVariable(KeystorePasswordVariable);
            var keyAliasPassword = Environment.GetEnvironmentVariable(KeyAliasPasswordVariable);

            if (!string.IsNullOrEmpty(keystorePassword))
            {
                PlayerSettings.Android.keystorePass = keystorePassword;
            }

            if (!string.IsNullOrEmpty(keyAliasPassword))
            {
                PlayerSettings.Android.keyaliasPass = keyAliasPassword;
            }

            if (PlayerSettings.Android.useCustomKeystore)
            {
                if (string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) ||
                    string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
                {
                    Fail($"Android signing passwords are not set. Define {KeystorePasswordVariable} and " +
                         $"{KeyAliasPasswordVariable}, or enter them in Player Settings → Publishing Settings.");
                    return false;
                }
            }
            else
            {
                Debug.LogWarning("⚠️ Android build is signed with the debug keystore; Google Play will not accept it.");
            }

            EditorUserBuildSettings.buildAppBundle = settings.BuildAppBundle;

#if UNITY_ANDROID
            UnityEditor.Android.UserBuildSettings.DebugSymbols.level = ToDebugSymbolLevel(settings.DebugSymbols);
#endif
            return true;
        }

#if UNITY_ANDROID
        private static Unity.Android.Types.DebugSymbolLevel ToDebugSymbolLevel(AndroidDebugSymbols symbols)
        {
            switch (symbols)
            {
                case AndroidDebugSymbols.None: return Unity.Android.Types.DebugSymbolLevel.None;
                case AndroidDebugSymbols.SymbolTable: return Unity.Android.Types.DebugSymbolLevel.SymbolTable;
                case AndroidDebugSymbols.Full: return Unity.Android.Types.DebugSymbolLevel.Full;
                default: throw new ArgumentOutOfRangeException(nameof(symbols), symbols, null);
            }
        }
#endif

        private static string[] GetEnabledScenes()
        {
            return (from scene in EditorBuildSettings.scenes where scene.enabled select scene.path).ToArray();
        }

        private static void HandleBuildResult(BuildPlatform platform, BuildSummary summary, string buildPath)
        {
            switch (summary.result)
            {
                case BuildResult.Succeeded:
                    Debug.Log($"✅ {platform} build succeeded: {summary.totalSize / 1048576f:F2} MB at {buildPath}");
                    return;
                case BuildResult.Failed:
                    Fail($"{platform} build failed with {summary.totalErrors} error(s).");
                    break;
                case BuildResult.Cancelled:
                    Fail($"{platform} build was cancelled.");
                    break;
                default:
                    Fail($"{platform} build returned {summary.result}.");
                    break;
            }
        }

        /// <summary>
        /// Logs the error and, in batch mode (CI), exits with code 1 so the build step is reported as failed.
        /// An interactive Editor is left running.
        /// </summary>
        private static void Fail(string message)
        {
            Debug.LogError($"❌ {message}");

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}

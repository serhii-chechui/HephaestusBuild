#if HEPHAESTUS_ADDRESSABLES
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Pipeline.Utilities;
#endif
using UnityEngine;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Builds Addressables content for the active build target. Does nothing in projects without the
    /// Addressables package (com.unity.addressables).
    /// </summary>
    public static class AddressablesBuilder
    {
        // Addressables' internal EditorPrefs key for Preferences → Addressables → Build Addressables on build Player.
        private const string BuildWithPlayerPreferenceKey = "Addressables.BuildAddressablesWithPlayerBuild";

        /// <summary>
        /// Returns false when the content build failed; the player must not be built then.
        /// </summary>
        public static bool Build(AddressablesBuildMode mode)
        {
#if HEPHAESTUS_ADDRESSABLES
            if (mode == AddressablesBuildMode.Skip)
            {
                return true;
            }

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.Log("ℹ️ No Addressables settings in the project, skipping the content build");
                return true;
            }

            if (mode == AddressablesBuildMode.CleanBuild)
            {
                AddressableAssetSettings.CleanPlayerContent();
                BuildCache.PurgeCache(false);
                Debug.Log("🧹 Cleaned Addressables content and the build cache");
            }

            if (BuildsWithPlayer(settings))
            {
                Debug.Log("ℹ️ Addressables are set to build with the player, skipping the separate content build");
                return true;
            }

            AddressableAssetSettings.BuildPlayerContent(out var result);
            if (!string.IsNullOrEmpty(result.Error))
            {
                Debug.LogError($"❌ Addressables build failed: {result.Error}");
                return false;
            }

            Debug.Log($"✅ Addressables built in {result.Duration:F1} s");
#endif
            return true;
        }

#if HEPHAESTUS_ADDRESSABLES
        /// <summary>
        /// Mirrors Addressables' own check: "Use global Settings" reads the Preferences toggle, which is on by default.
        /// </summary>
        private static bool BuildsWithPlayer(AddressableAssetSettings settings)
        {
            switch (settings.BuildAddressablesWithPlayerBuild)
            {
                case AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer:
                    return true;
                case AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer:
                    return false;
                default:
                    return EditorPrefs.GetBool(BuildWithPlayerPreferenceKey, true);
            }
        }
#endif
    }
}

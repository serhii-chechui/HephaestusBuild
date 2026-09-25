using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Per-project build settings. The build script uses the first asset of this type found in the project;
    /// without one it builds with the defaults below.
    /// </summary>
    [CreateAssetMenu(fileName = nameof(HephaestusBuildSettings), menuName = "Hephaestus/Build/Build Settings")]
    public class HephaestusBuildSettings : ScriptableObject
    {
        public const string DefaultAssetPath = "Assets/Hephaestus/Config/Build/HephaestusBuildSettings.asset";

        [Header("Output")]
        [Tooltip("Folder for the builds, relative to the project root. Each platform builds into its own subfolder.")]
        [SerializeField] private string outputDirectory = "Build";

        [Tooltip("Delete the platform folder before building. Incremental iOS builds into a reused Xcode project " +
                 "have broken framework linking, so a clean folder is the reliable default. " +
                 "The \"iOS (Append)\" menu item ignores this setting.")]
        [SerializeField] private bool cleanOutput = true;

        [Header("Addressables")]
        [Tooltip("Build Addressables content before the player. Skipped when Addressables settings are set to " +
                 "build with the player (in the Addressables settings or, for \"Use global Settings\", in Preferences), so the content is never built twice.")]
        [SerializeField] private AddressablesBuildMode addressables = AddressablesBuildMode.Build;

        [Header("iOS")]
        [SerializeField] private AppCategory appCategory = AppCategory.Games;

        [Tooltip("Written to Info.plist as ITSAppUsesNonExemptEncryption unless the key is already there. " +
                 "Leave off for games that only use HTTPS, so App Store Connect stops asking about export compliance.")]
        [SerializeField] private bool usesNonExemptEncryption;

        [Tooltip("NSUserTrackingUsageDescription for the App Tracking Transparency prompt. " +
                 "Empty: the key is not added. An existing value (e.g. from an ads SDK) is kept.")]
        [SerializeField] private string userTrackingUsageDescription = "";

        [Tooltip("System frameworks linked into the UnityFramework target, e.g. AVFoundation.framework " +
                 "for native plugins that need it.")]
        [SerializeField] private List<string> frameworks = new List<string>();

        [Tooltip("Re-encode the generated app icons without an alpha channel. App Store Connect rejects icons with alpha.")]
        [SerializeField] private bool flattenAppIcons = true;

        [Tooltip("Transparent icon pixels are composited over this colour before the alpha channel is dropped.")]
        [SerializeField] private Color iconBackgroundColor = Color.white;

        [Header("Android")]
        [Tooltip("Build an Android App Bundle (.aab) for Google Play instead of an .apk.")]
        [SerializeField] private bool buildAppBundle = true;

        [SerializeField] private AndroidDebugSymbols debugSymbols = AndroidDebugSymbols.SymbolTable;

        public string OutputDirectory => outputDirectory;
        public bool CleanOutput => cleanOutput;
        public AddressablesBuildMode Addressables => addressables;
        public AppCategory AppCategory => appCategory;
        public bool UsesNonExemptEncryption => usesNonExemptEncryption;
        public string UserTrackingUsageDescription => userTrackingUsageDescription;
        public IReadOnlyList<string> Frameworks => frameworks;
        public bool FlattenAppIcons => flattenAppIcons;
        public Color IconBackgroundColor => iconBackgroundColor;
        public bool BuildAppBundle => buildAppBundle;
        public AndroidDebugSymbols DebugSymbols => debugSymbols;

        /// <summary>
        /// The project's settings asset, or an unsaved instance with the defaults when the project has none.
        /// </summary>
        public static HephaestusBuildSettings Load()
        {
            var asset = Find();
            return asset != null ? asset : CreateInstance<HephaestusBuildSettings>();
        }

        /// <summary>
        /// The project's settings asset, created at <see cref="DefaultAssetPath"/> when the project has none.
        /// </summary>
        public static HephaestusBuildSettings LoadOrCreateAsset()
        {
            var asset = Find();
            if (asset != null)
            {
                return asset;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(DefaultAssetPath));
            AssetDatabase.Refresh();

            asset = CreateInstance<HephaestusBuildSettings>();
            AssetDatabase.CreateAsset(asset, DefaultAssetPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[HephaestusBuild] Created build settings at {DefaultAssetPath}");
            return asset;
        }

        private static HephaestusBuildSettings Find()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(HephaestusBuildSettings)}");
            if (guids.Length == 0)
            {
                return null;
            }

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            if (guids.Length > 1)
            {
                Debug.LogWarning($"[HephaestusBuild] {guids.Length} build settings assets found, using {path}");
            }

            return AssetDatabase.LoadAssetAtPath<HephaestusBuildSettings>(path);
        }
    }
}

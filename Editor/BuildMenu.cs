using UnityEditor;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// The Hephaestus → Build menu.
    /// </summary>
    public static class BuildMenu
    {
        private const string Root = "Hephaestus/Build/";

        [MenuItem(Root + "iOS", priority = 0)]
        public static void BuildIOS() => BuildScript.BuildIOS();

        [MenuItem(Root + "iOS (Append)", priority = 1)]
        public static void BuildIOSAppend() => BuildScript.BuildIOSAppend();

        [MenuItem(Root + "Android", priority = 2)]
        public static void BuildAndroid() => BuildScript.BuildAndroid();

        [MenuItem(Root + "macOS", priority = 3)]
        public static void BuildMacOS() => BuildScript.BuildMacOS();

        [MenuItem(Root + "Windows", priority = 4)]
        public static void BuildWindows() => BuildScript.BuildWindows();

        [MenuItem(Root + "Settings", priority = 100)]
        public static void SelectSettings()
        {
            var settings = HephaestusBuildSettings.LoadOrCreateAsset();
            Selection.activeObject = settings;
            EditorGUIUtility.PingObject(settings);
        }
    }
}

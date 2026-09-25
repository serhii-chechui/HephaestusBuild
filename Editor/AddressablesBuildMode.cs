namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// What the build script does with Addressables content before building the player.
    /// Ignored when the project has no Addressables package or settings.
    /// </summary>
    public enum AddressablesBuildMode
    {
        /// <summary>Leave Addressables alone (build them yourself or let Addressables build with the player).</summary>
        Skip,

        /// <summary>Build Addressables content for the target platform, reusing the build cache.</summary>
        Build,

        /// <summary>Clean the previous content and the build cache, then build Addressables content.</summary>
        CleanBuild
    }
}

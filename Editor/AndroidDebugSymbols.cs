namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Native debug symbols packed next to the Android build (Google Play uses them to symbolicate crashes).
    /// </summary>
    public enum AndroidDebugSymbols
    {
        None,
        SymbolTable,
        Full
    }
}

using System;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    public static class AppCategoryExtensions
    {
        /// <summary>
        /// Apple's category identifier, e.g. <see cref="AppCategory.ArcadeGames"/> → "public.app-category.arcade-games".
        /// Returns null for <see cref="AppCategory.None"/>.
        /// </summary>
        public static string ToIdentifier(this AppCategory category)
        {
            switch (category)
            {
                case AppCategory.None: return null;
                case AppCategory.Games: return "public.app-category.games";
                case AppCategory.ActionGames: return "public.app-category.action-games";
                case AppCategory.AdventureGames: return "public.app-category.adventure-games";
                case AppCategory.ArcadeGames: return "public.app-category.arcade-games";
                case AppCategory.BoardGames: return "public.app-category.board-games";
                case AppCategory.CardGames: return "public.app-category.card-games";
                case AppCategory.CasinoGames: return "public.app-category.casino-games";
                case AppCategory.DiceGames: return "public.app-category.dice-games";
                case AppCategory.EducationalGames: return "public.app-category.educational-games";
                case AppCategory.FamilyGames: return "public.app-category.family-games";
                case AppCategory.KidsGames: return "public.app-category.kids-games";
                case AppCategory.MusicGames: return "public.app-category.music-games";
                case AppCategory.PuzzleGames: return "public.app-category.puzzle-games";
                case AppCategory.RacingGames: return "public.app-category.racing-games";
                case AppCategory.RolePlayingGames: return "public.app-category.role-playing-games";
                case AppCategory.SimulationGames: return "public.app-category.simulation-games";
                case AppCategory.SportsGames: return "public.app-category.sports-games";
                case AppCategory.StrategyGames: return "public.app-category.strategy-games";
                case AppCategory.TriviaGames: return "public.app-category.trivia-games";
                case AppCategory.WordGames: return "public.app-category.word-games";
                default: throw new ArgumentOutOfRangeException(nameof(category), category, null);
            }
        }
    }
}

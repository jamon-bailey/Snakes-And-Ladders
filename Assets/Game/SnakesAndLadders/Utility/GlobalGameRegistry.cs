
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-27-2026

namespace SnakesAndLadders.Utility {

    // Snakes and Ladders game context
    public static class GlobalGameRegistry {
        public const string TileNamePrefix = "Tile_";
        public const string BoardTilesParentID = "Board_Surface";
        public const string GameUICanvasID = "Game_UI_Canvas";
        public const string ScorePanelID = "Score_Panel";
        public const string Player1ScoreTextID = "Player_1_Score";
        public const string Player2ScoreTextID = "Player_2_Score";
        public const string DiceRollButtonID = "Dice_Roll_Button";




        // Game Scene Identifiers
        public const string MainMenuScene = "MainMenu";
        public const string GameLevelScene = "GameLevel";

        // Player 1 Main Menu Input Identifiers
        public const string P1SetupCardID = "Player1_Setup_Card";
        public const string P1NameInputID = "Player1_Name_Input";
        public const string P1ColorDropdownID = "Player1_Color_Dropdown";

        // Player 2 Main Menu Input Identifiers
        public const string P2SetupCardID = "Player2_Setup_Card";
        public const string P2NameInputID = "Player2_Name_Input";
        public const string P2ColorDropdownID = "Player2_Color_Dropdown";

        // Main Menu Single-Player Indicator Identifier
        public const string SinglePlayerToggleID = "Single_Player_Toggle";

        // Game Board Tile Tag Names
        public const string SnakeTileTag = "SnakeTile";
        public const string LadderTileTag = "LadderTile";

        // Debug Constants
        public const string GameLogPrefix = "[SnakesAndLadders]:";
    }

}

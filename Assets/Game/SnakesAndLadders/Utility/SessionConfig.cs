
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 2 Project)
// 03-26-2026

using UnityEngine;

namespace SnakesAndLadders.Utility {

    // Carries player configuration across the MainMenu and GameLevel
    // scene boundary.
    public static class SessionConfig
    {
        // Player display names
        public static string PlayerOneName { get; private set; } = "Player 1";
        public static string PlayerTwoName { get; private set; } = "Player 2";

        // Player token colors
        public static Color PlayerOneColor { get; private set; } = Color.blue;
        public static Color PlayerTwoColor { get; private set; } = Color.red;

        // True when Player 2 is CPU-controlled
        public static bool IsSinglePlayer { get; private set; } = false;

        // True when both players are CPU-controlled
        public static bool IsSimulationMode { get; private set; } = false;

        // Called by MainMenuInputHandler before loading game scene
        public static void Commit(
            string playerOneName,
            string playerTwoName,
            Color playerOneColor,
            Color playerTwoColor,
            bool isSinglePlayer,
            bool isSimulationMode)
        {
            PlayerOneName = string.IsNullOrWhiteSpace(playerOneName)
                ? "Player 1"
                : playerOneName.Trim();

            PlayerTwoName = string.IsNullOrWhiteSpace(playerTwoName)
                ? "Player 2"
                : playerTwoName.Trim();

            PlayerOneColor = playerOneColor;
            PlayerTwoColor = playerTwoColor;
            IsSinglePlayer = isSinglePlayer;
            IsSimulationMode = isSimulationMode;

            if (isSinglePlayer)
                PlayerTwoName = "CPU";
            else if (isSimulationMode)
            {
                PlayerOneName = "CPU 1";
                PlayerTwoName = "CPU 2";
            }
        }
    }

}

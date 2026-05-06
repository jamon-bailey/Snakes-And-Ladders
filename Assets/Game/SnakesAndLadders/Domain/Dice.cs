
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-28-2026

using Random = System.Random;

namespace SnakesAndLadders.Domain {

    // Snakes and Ladders dice simulator
    public static class Dice {
        private static readonly Random RandomGen;
        private const byte MinRoll = 1;
        private const byte MaxRoll = 6;

        static Dice()
        {
            RandomGen = new Random();
        }

        public static byte Roll() =>
            (byte)RandomGen.Next(MinRoll, MaxRoll + 1);
        // System.Random.Next is non-inclusive of upper bound
    }

}

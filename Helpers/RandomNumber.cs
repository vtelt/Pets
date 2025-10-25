using System;

namespace PetStoreApiFramework.Helpers
{
    public static class RandomGenerator
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Generates a random integer within a specified range.
        /// </summary>
        public static long GenerateRandomId(long min = 10000, long max = 99999)
        {
            return _random.NextInt64(min, max);
        }
    }
}

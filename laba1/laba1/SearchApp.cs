using System;

namespace laba1
{
    public static class SearchApp
    {
        public const int MIN_N = 1;
        public const int MAX_N = 1000;
        public const double MIN_VALUE = -10000;
        public const double MAX_VALUE = 10000;

        public static int SequentialSearch(double[] array, double key)
        {
            for (int i = 0; i < array.Length; i++)
                if (Math.Abs(array[i] - key) < 1e-9)
                    return i;
            return -1;
        }

        public static bool ValidateN(int n) => n >= MIN_N && n <= MAX_N;

        public static bool ValidateValue(double value) =>
            !double.IsNaN(value) && !double.IsInfinity(value)
            && value >= MIN_VALUE && value <= MAX_VALUE;
    }
}
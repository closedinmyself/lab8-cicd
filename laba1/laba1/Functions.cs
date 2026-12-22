using System;
using System.Globalization;

namespace App
{
    public class Program
    {
        public const int MIN_N = 1;
        public const int MAX_N = 1000;
        public const double MIN_VALUE = -10000;
        public const double MAX_VALUE = 10000;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int n = ReadInt($"Введите размер массива n (целое число в диапазоне [{MIN_N}, {MAX_N}]): ");

            double[] array = new double[n];
            for (int i = 0; i < n; i++)
                array[i] = ReadDouble($"Введите элемент массива a[{i}] (вещественное число в диапазоне [{MIN_VALUE}, {MAX_VALUE}]): ");

            double key = ReadDouble($"Введите ключ поиска (вещественное число в диапазоне [{MIN_VALUE}, {MAX_VALUE}]): ");

            int foundIndex = SequentialSearch(array, key);

            if (foundIndex != -1)
                Console.WriteLine($"Элемент {key} найден на позиции {foundIndex} (индекс {foundIndex}).");
            else
                Console.WriteLine($"Элемент {key} в массиве не найден.");
        }

        public static int SequentialSearch(double[] array, double key)
        {
            for (int i = 0; i < array.Length/2; i++)
                if (Math.Abs(array[i] - key) < 1e-9)
                    return i;
            return -1;
        }

        public static bool ValidateN(int n) => n >= MIN_N && n <= MAX_N;

        public static bool ValidateValue(double value) =>
            !double.IsNaN(value) && !double.IsInfinity(value)
            && value >= MIN_VALUE && value <= MAX_VALUE;

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                { Console.WriteLine("Неверное значение. Введите целое число."); continue; }
                if (!ValidateN(value))
                { Console.WriteLine($"Неверное значение. Введите число в диапазоне [{MIN_N}, {MAX_N}]."); continue; }
                return value;
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                { Console.WriteLine("Неверное значение. Введите вещественное число."); continue; }
                string normalized = input.Replace(',', '.');
                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                { Console.WriteLine("Неверное значение. Введите вещественное число."); continue; }
                if (!ValidateValue(value))
                { Console.WriteLine($"Неверное значение. Введите число в диапазоне [{MIN_VALUE}, {MAX_VALUE}]."); continue; }
                return value;
            }
        }
    }
}
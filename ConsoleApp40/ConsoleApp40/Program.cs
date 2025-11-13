using System.Data;
using System;

namespace ConsoleApp40
{
    /*public class Program
    {
        public delegate bool NumberFilter(int n);
        static void Main(string[] args)
        {
            int[] numbers = { 12, 34, 45, 23, 36, 57, 88, -17 };

            NumberFilter evenFilter = n => n % 2 == 0;

            NumberFilter oddFilter = n => n % 2 != 0;

            NumberFilter positiveFilter = n => n > 0;

            NumberFilter negativeFilter = n => n < 0;

            List<int> evenNumbers = ApplyFilter(numbers, evenFilter);
            List<int> oddNumbers = ApplyFilter(numbers, oddFilter);
            List<int> positiveNumbers = ApplyFilter(numbers, positiveFilter);
            List<int> negativeNumbers = ApplyFilter(numbers, negativeFilter);

            Console.Write($"Cut ededler: ");
            foreach (int n in evenNumbers)
            {
                Console.Write(n + " ");
            }
            Console.Write($"\nTek ededler: ");
            foreach (int n in oddNumbers)
            {
                Console.Write(n + " ");
            }
            Console.Write($"\nMusbet ededler: ");
            foreach (int n in positiveNumbers)
            {
                Console.Write(n + " ");
            }
            Console.Write($"\nMenfi ededler: ");
            foreach (int n in negativeNumbers)
            {
                Console.Write(n + " ");
            }
        }
        static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
        {
            List<int> result = new List<int>();

            foreach (int number in numbers)
            {
                if (filter(number))
                {
                    result.Add(number);
                }
            }
            return result;
        }
    }*/

    /*public class Program
    {
        public delegate int Compare(int a, int b);
        public static void Main(String[] args)
        {
            int[] arr = { 2, 1, -4, 7, 9 };

            Console.Write("Artan Siralama: ");
            CustomSort(arr, (a, b) => a.CompareTo(b));
            foreach (int n in arr) 
            { 
                Console.Write(n + " "); 
            }

            Console.Write($"\nAzalan Siralama: ");
            CustomSort(arr, (a, b) => b.CompareTo(a));
            foreach (int n in arr)
            {
                Console.Write(n + " ");
            }

            Console.Write($"\nTek ededler evvel, cütler sonra:");
            CustomSort(arr, (a, b) =>
            {
                if ( a % 2 != 0 && b % 2 == 0)      return -1;
                if (a % 2 == 0 && b % 2 != 0)     return 1;
                return a.CompareTo(b);
            });
            foreach (int n in arr)
            {
                Console.Write(n + " ");
            }

            Console.Write($"\nModul deyere göre sıralama:");
            CustomSort(arr, (a, b) => Math.Abs(a).CompareTo(Math.Abs(b)));
            foreach (int n in arr)
            {
                Console.Write(n + " ");
            }

        }

        public static void CustomSort(int[] arr, Compare cmp)
        {
            Array.Sort(arr, (a, b) => cmp(a, b));
        }
    }*/

    /*public class Program
    {
        public delegate void Logger(string text);
        public static void Main(string[] args)
        {
            Logger consoleLogger = ConsoleLogger;
            Logger timeLogger = TimeLogger;
            Logger upperLogger = UpperCaseLogger;
            Logger fileLogger = FileLogger;

            LogMessage("Salam Aleykum", consoleLogger);
            LogMessage("Salam Aleykum", timeLogger);
            LogMessage("Salam Aleykum", upperLogger);
            LogMessage("Salam Aleykum", fileLogger);
        }

        public static void LogMessage(string text, Logger logger) 
        {
            logger(text);
        }

        public static void ConsoleLogger(string text) 
        {
            Console.WriteLine(text);
        }

        public static void TimeLogger(string text) 
        {
            Console.WriteLine($"{DateTime.Now} : {text}");
        }

        public static void UpperCaseLogger(string text) 
        {
            Console.WriteLine(text.ToUpper());
        }

        public static void FileLogger(string text)
        {
            Console.WriteLine($"File yazıldı: {text}");
        }

    }*/
}

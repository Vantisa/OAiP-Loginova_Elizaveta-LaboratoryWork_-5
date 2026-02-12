using System;

namespace MyProgect12
{
    public class LinearEquation
    {
        public double first;
        public double second;

        public void Read()
        {
            bool normInput = false;
            while (!normInput)
            {
                Console.Write("Введите коэффициент A: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out first))
                    normInput = true;
                else
                    Console.WriteLine("Введите число");
            }

            normInput = false;
            while (!normInput)
            {
                Console.Write("Введите коэффициент B: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out second))
                    normInput = true;
                else
                    Console.WriteLine("Введите число");
            }
        }

        public double? Function()
        {
            if (first == 0)
            {
                if (second == 0)
                {
                    Console.WriteLine("Бесконечно много решений");
                    return double.PositiveInfinity;
                }
                else
                {
                    Console.WriteLine("Нет решений");
                    return null;
                }
            }
            return -second / first;
        }

        public void Display()
        {
            if (second >= 0)
                Console.WriteLine($"y = {first:F2}x + {second:F2}");
            else
                Console.WriteLine($"y = {first:F2}x - {Math.Abs(second):F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LinearEquation eq = new LinearEquation();
            eq.Read();
            eq.Display();

            double? root = eq.Function();
            if (root.HasValue && root.Value != double.PositiveInfinity && root.Value != double.NegativeInfinity)
                Console.WriteLine($"x = {root.Value:F4}");
        }
    }
}

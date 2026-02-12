using System;

namespace MyProject
{
    public class Koord
    {
        public int degrees;
        public float minutes;
        public char direction;

        public void Read()
        {
            bool valid = false;
            while (!valid)
            {
                Console.Write("Введите градусы (0-180 для долготы, 0-90 для широты): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out degrees))
                {
                    valid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите целое число.");
                }
            }

            valid = false;
            while (!valid)
            {
                Console.Write("Введите минуты (0-60): ");
                string input = Console.ReadLine();
                if (float.TryParse(input, out minutes))
                {
                    if (minutes >= 0 && minutes < 60)
                        valid = true;
                    else
                        Console.WriteLine("Минуты должны быть от 0 до 60");
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
            }

            valid = false;
            while (!valid)
            {
                Console.Write("Введите направление (N, S, E, W): ");
                string input = Console.ReadLine();
                if (input.Length == 1)
                {
                    char dir = char.ToUpper(input[0]);
                    if (dir == 'N' || dir == 'S' || dir == 'E' || dir == 'W')
                    {
                        direction = dir;
                        valid = true;
                    }
                    else
                    {
                        Console.WriteLine("Направление должно быть N, S, E или W");
                    }
                }
                else
                {
                    Console.WriteLine("Введите один символ");
                }
            }
        }

        public void Display()
        {
            Console.WriteLine($"{degrees}° {minutes:F2}' {direction}");
        }

        public string GetHemisphere()
        {
            if (direction == 'N') return "Северное полушарие";
            if (direction == 'S') return "Южное полушарие";
            if (direction == 'E') return "Восточное полушарие";
            if (direction == 'W') return "Западное полушарие";
            return "Неизвестно";
        }

        public double ToDecimalDegrees()
        {
            double result = degrees + (minutes / 60.0);
            if (direction == 'S' || direction == 'W')
                result = -result;
            return result;
        }

        public static double Distance(Koord coord1, Koord coord2)
        {
            double lat1 = coord1.ToDecimalDegrees();
            double lon1 = (coord1.direction == 'E' || coord1.direction == 'W') ?
                         coord1.ToDecimalDegrees() : 0;

            double lat2 = coord2.ToDecimalDegrees();
            double lon2 = (coord2.direction == 'E' || coord2.direction == 'W') ?
                         coord2.ToDecimalDegrees() : 0;

            if (coord1.direction == 'N' || coord1.direction == 'S')
                lat1 = coord1.ToDecimalDegrees();
            if (coord2.direction == 'N' || coord2.direction == 'S')
                lat2 = coord2.ToDecimalDegrees();

            const double R = 111.0;

            double latDistance = Math.Abs(lat1 - lat2) * R;

            double lonDistance = Math.Abs(lon1 - lon2) * R * Math.Cos((lat1 + lat2) * Math.PI / 360.0);

            double distance = Math.Sqrt(latDistance * latDistance + lonDistance * lonDistance);

            return distance;
        }

        public static void CalculateDistance()
        {
            Console.WriteLine("\n Первая точка");
            Koord point1 = new Koord();
            point1.Read();

            Console.WriteLine("\nВторая точка");
            Koord point2 = new Koord();
            point2.Read();

            Console.WriteLine("\nРезультаты");
            Console.Write("Точка 1: ");
            point1.Display();
            Console.WriteLine($"Полушарие: {point1.GetHemisphere()}");

            Console.Write("\nТочка 2: ");
            point2.Display();
            Console.WriteLine($"Полушарие: {point2.GetHemisphere()}");

            double dist = Distance(point1, point2);
            Console.WriteLine($"\nРасстояние между точками: {dist:F2} км");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 - Ввести координаты точки");
                Console.WriteLine("2 - Вычислить расстояние между двумя точками");
                Console.WriteLine("3 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Koord coord = new Koord();
                    coord.Read();
                    Console.WriteLine("\nКоординаты:");
                    coord.Display();
                    Console.WriteLine($"Полушарие: {coord.GetHemisphere()}");
                    Console.WriteLine($"В десятичных градусах: {coord.ToDecimalDegrees():F6}");
                }
                else if (choice == "2")
                {
                    Koord.CalculateDistance();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Выход из программы");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный выбор");
                }
            }
        }
    }
}
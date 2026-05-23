using System;

namespace IDZ_1_MVP_1.Vector3D
{
    public interface ILengthProvider
    {
        double GetLength();
    }

    public abstract class Vector : ILengthProvider
    {
        public abstract double GetLength();
        public override abstract string ToString();

        ~Vector()
        {
            Console.WriteLine($"Вектор {this} уничтожен");
        }
    }

    public class Vector3D : Vector
    {
        private double _x, _y, _z;

        public double X { get => _x; }
        public double Y { get => _y; }
        public double Z { get => _z; }

        public Vector3D(double x, double y, double z)
        {
            _x = x;
            _y = y;
            _z = z;
            Console.WriteLine($"Вектор {this} создан");
        }

        public override double GetLength()
            => Math.Sqrt(_x * _x + _y * _y + _z * _z);

        public Vector3D Add(Vector3D otherVector)
            => new Vector3D(_x + otherVector.X, _y + otherVector.Y, _z + otherVector.Z);

        public Vector3D Sub(Vector3D otherVector)
            => new Vector3D(_x - otherVector.X, _y - otherVector.Y, _z - otherVector.Z);

        public double Dot(Vector3D otherVector)
            => (_x * otherVector.X + _y * otherVector.Y + _z * otherVector.Z);

        public Vector3D Multi(double scalar)
            => new Vector3D(_x * scalar, _y * scalar, _z * scalar);

        public bool IsEqual(Vector3D otherVector)
            => Math.Abs(_x - otherVector.X) < 1e-9
            && Math.Abs(_y - otherVector.Y) < 1e-9
            && Math.Abs(_z - otherVector.Z) < 1e-9;

        public bool IsLonger(Vector3D otherVector)
            => GetLength() > otherVector.GetLength();

        public override string ToString()
            => $"{_x},{_y},{_z}";

        public static double[] ReadCoords()
        {
            while (true)
            {
                Console.WriteLine("Введите координаты вектора(x, y, z): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: пустая строка. Попробуйте снова.");
                    continue;
                }

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 3)
                {
                    Console.WriteLine($"Ошибка: введено всего {parts.Length} значений. Нужно минимум 3 числа. Попробуйте снова.");
                    continue;
                }

                double[] coords = new double[3];
                bool isValidInput = true;

                for (int i = 0; i < 3; i++)
                {
                    if (!double.TryParse(parts[i], out coords[i]))
                    {
                        Console.WriteLine($"Ошибка: '{parts[i]}' не является числом. Попробуйте снова.");
                        isValidInput = false;
                        break;
                    }
                }

                if (isValidInput)
                {
                    return coords;
                }
            }
        }
    }

    public class Program
    {
        static void Main()
        {
            const string CommandGetLength = "1";
            const string CommandAddVector = "2";
            const string CommandSubVector = "3";
            const string CommandDotVector = "4";
            const string CommandMultiScalar = "5";
            const string CommandCompareVector = "6";
            const string CommandExit = "7";

            string userInput;

            Vector3D vector3D = GetVector3D();
            Vector3D otherVector3D;

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine($"Координаты вектора: {vector3D}");

                Console.WriteLine($"{CommandGetLength}) Получить длину вектора" +
                  $"\n{CommandAddVector}) Сложить с вектором" +
                  $"\n{CommandSubVector}) Вычесть вектор" +
                  $"\n{CommandDotVector}) Скалярное произведение с вектором" +
                  $"\n{CommandMultiScalar}) Умножить на число" +
                  $"\n{CommandCompareVector}) Сравнить с вектором" +
                  $"\n{CommandExit}) Выход");

                Console.Write("Введите команду: ");
                userInput = Console.ReadLine();



                switch (userInput)
                {
                    case CommandGetLength:
                        Console.WriteLine($"Длина вектора: {vector3D.GetLength()}");
                        break;

                    case CommandAddVector:
                        otherVector3D = GetVector3D();
                        Console.WriteLine($"Результат: {vector3D.Add(otherVector3D)}");
                        break;

                    case CommandSubVector:
                        otherVector3D = GetVector3D();
                        Console.WriteLine($"Результат: {vector3D.Sub(otherVector3D)}");
                        break;

                    case CommandDotVector:
                        otherVector3D = GetVector3D();
                        Console.WriteLine($"Результат: {vector3D.Dot(otherVector3D)}");
                        break;

                    case CommandMultiScalar:
                        userInput = Console.ReadLine();

                        if (double.TryParse(userInput, out double scalarInput))
                        {
                            Console.WriteLine($"Результат: {vector3D.Multi(scalarInput)}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка ввода");
                        }
                        break;

                    case CommandCompareVector:
                        otherVector3D = GetVector3D();
                        string equalStr = vector3D.IsEqual(otherVector3D) ? "Равны" : "Не равны";
                        string longerStr = vector3D.IsLonger(otherVector3D) ? "Длиннее" : "Не длиннее";
                        Console.WriteLine($"Результат: {equalStr}, {longerStr}");
                        break;

                    case CommandExit:
                        isRunning = false;
                        break;

                }

                if (isRunning)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static Vector3D GetVector3D()
        {
            double[] coords = Vector3D.ReadCoords();
            Vector3D vector3D = new Vector3D(coords[0], coords[1], coords[2]);
            return vector3D;
        }
    }
}

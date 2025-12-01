using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ///Лабораторная работа 7 
            //создаю массив из трех треугольников
            Triangle[] triangles = new Triangle[]
            {
                new Triangle(6, 8, 10),
                new Triangle(7, 7, 7),
                new Triangle(3, 4, 5)
            };
            //Вывожу созданный массив
            Console.WriteLine("Массив до сортировки");
            foreach (var triangle in triangles)
            {
                Console.WriteLine(triangle);
            }
            //сортировка массива
            Array.Sort(triangles);
            Console.WriteLine("Отсортированный массив");  //сортировка по возрастанию площади
            foreach (var triangle in triangles)
            {
                Console.WriteLine(triangle);
            }
            ///
            //вводим стороны треугольника
            Console.WriteLine("Введи длину стороны А");
            double a = double.Parse(Console.ReadLine()); 
            Console.WriteLine("Введи длину стороны B");
            double b = double.Parse(Console.ReadLine()); 
            Console.WriteLine("Введи длину стороны C");
            double c = double.Parse(Console.ReadLine());
            double side = a;

            Triangle triangle1 = new Triangle(a, b, c);
            triangle1.CheckTriangle();
            triangle1.Perimeter();
            triangle1.Square();
            triangle1.Display();

            Triangle triangle2 = new Triangle(side);
            triangle2.CheckTriangle();
            triangle2.Perimeter();
            triangle2.Square();
            triangle2.Display();
        }
    }
    class Triangle : IComparable<Triangle> 
    {
        private double sideA;
        private double sideB;
        private double sideC;
        /// <summary>
        //метод для сравнения площади треугольника
        public int CompareTo(Triangle other)
        {
            if (other == null) return 1;
            double thisSquare = this.Square();
            double otherSquare = other.Square();
            return thisSquare.CompareTo(otherSquare);
        }
        //преобразования для вывода 
        public override string ToString()
        {
            return ($"\nТреугольник со сторонами {sideA}, {sideB}, {sideC}, Площадь {Square()} ");
        }
        /// <summary>
        /// остальное из лабораторной 6 и 8 
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="c"></param>
        //Конструктор создания треугольника
        public Triangle(double a, double b, double c)
        {
            this.sideA = a;
            this.sideB = b;
            this.sideC = c;
            //Console.WriteLine($"\nТреугольник со сторонами a={a}, b={b}, c={c} создан");
        }
        //Конструктор создания равностороннего треугольника
        public Triangle(double side)
        {
            this.sideA = side;
            this.sideB = side;
            this.sideC = side;
            //Console.WriteLine($"\nРавносторонний треугольник со стороной {side} создан");
        }
        //проверка существования треугольника
        private bool RealTriangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                return false;
            return a + b > c && a + c > b && b + c > a;
        }
        public void CheckTriangle()
        {
            if (sideA + sideB > sideC && sideA + sideC > sideB && sideB + sideC > sideA)
            {
                //Console.WriteLine($"\nТреугольник со сторонами {sideA}, {sideB}, {sideC} существует");
            }
            else
            {
                //Console.WriteLine($"\nТреугольник со сторонами {sideA}, {sideB}, {sideC} не существует");
            }
        }
        // метод для расчета периметра 
        public double Perimeter()
        {
            double perimeter = sideA + sideB + sideC;
            //Console.WriteLine($"\nПериметр треугольника = {perimeter}");
            return perimeter;
        }
        //метод для расчета площади
        public double Square()
        {
            //треугольник равносторонний или нет
            if (sideA == sideB && sideA == sideC)
            //если треугольник равносторонний
            {
                double square = (Math.Sqrt(3) / 4 * sideA * sideA);
                //Console.WriteLine($"\nТреугольник равносторонний. Площадь треугольника = {square}");
                return square; // Добавлено возвращение значения
            }
            //если треугольник не равносторонний
            //считаем по формуле Герона
            else
            {
                double semiPerimeter = (sideA + sideB + sideC) / 2;
                double square = Math.Sqrt(semiPerimeter * (semiPerimeter - sideA) * (semiPerimeter - sideB) * (semiPerimeter - sideC));
                //Console.WriteLine($"\nТреугольник неравносторонний. Площадь треугольника = {square}");
                return square;
            }
        }
        //метод выводящий длины сторон на экран
        public void Display()
        {
            Console.WriteLine($"\nСтороны треугольника равны: сторона a = {sideA}, b = {sideB}, c = {sideC}");
        }
    }
}

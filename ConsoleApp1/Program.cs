using System;
using System.Drawing;
using System.Security.Principal;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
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
            triangle1.Side();
            triangle1.Rotate();

            Triangle triangle2 = new Triangle(side);
            triangle2.CheckTriangle();
            triangle2.Perimeter();
            triangle2.Square();
            Console.WriteLine(new string('-', 70));

            //вводим радиус окружности
            Console.Write("Введи радиус окружности ");
            double radius = double.Parse(Console.ReadLine());
            Circle circle = new Circle(radius);
            circle.Square();
            circle.Perimeter();
            circle.Radius();
            Console.WriteLine(new string('-', 70));

            //вводим сторону квадрата
            Console.Write("Введи сторону квадрата ");
            double squareSide = double.Parse(Console.ReadLine());
            Foursquare foursquare = new Foursquare(squareSide);
            foursquare.Perimeter();
            foursquare.Square();
            foursquare.Side();
            foursquare.Rotate();
        }
    }
    //интерфейс поворота
    public interface IRotatable 
    {
        void Rotate(); 
    }
    //базовый класс для всех наследовательных классов Triangle, Circle, Foursquare
    public abstract class Shape 
    {
        public abstract double Perimeter();
        public abstract double Square();
    }
    internal class Triangle : Shape
    {
        private double sideA;
        private double sideB;
        private double sideC;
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
        public override double Perimeter()
        {
            double perimeter = sideA + sideB + sideC;
            Console.WriteLine($"\nПериметр треугольника = {perimeter}");
            return perimeter;
        }
        //метод для расчета площади
        public override double Square()
        {
            //треугольник равносторонний или нет
            if (sideA == sideB && sideA == sideC)
            //если треугольник равносторонний
            {
                double square = (Math.Sqrt(3) / 4 * sideA * sideA);
                Console.WriteLine($"\nТреугольник равносторонний. Площадь треугольника = {square}");
                return square; // Добавлено возвращение значения
            }
            //если треугольник не равносторонний
            //считаем по формуле Герона
            else
            {
                double semiPerimeter = (sideA + sideB + sideC) / 2;
                double square = Math.Sqrt(semiPerimeter * (semiPerimeter - sideA) * (semiPerimeter - sideB) * (semiPerimeter - sideC));
                Console.WriteLine($"\nТреугольник неравносторонний. Площадь треугольника = {square}");
                return square;
            }
        }
        //поворот треугольника
        public void Rotate()
        {
            Console.WriteLine($"Треугольник со сторонами {sideA}, {sideB}, {sideC} повернут на 90 градусов");
        }
        //вывод сторон треугольника на экран
        public double Side()
        {
            Console.WriteLine($"Стороны треугольника равны {sideA}, {sideB}, {sideC}");
            return sideA; 
            return sideB;
            return sideC;
        }
    }
    public class Circle : Shape
    {
        private readonly double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double Perimeter()
        {
            double perimeter = 2 * Math.PI * radius;
            Console.WriteLine($"\nПериметр окружности = {perimeter}");
            return perimeter;
        }
        public override double Square()
        {
            double square = Math.PI * radius * radius;
            Console.WriteLine($"\nПлощадь окружности = {square}");
            return square;
        }
        //Вывод радиуса на экран
        public double Radius()
        {
            Console.WriteLine($"\nРадиус окружности = {radius}");
            return radius;
        }
    }

    public class Foursquare : Shape
    {
        private double side;
        public Foursquare(double side)
        {
            this.side = side;
        }
        public override double Perimeter()
        {
            double perimeter = 4 * side;
            Console.WriteLine($"\nПериметр квадрата = {perimeter}");
            return perimeter;
        }
        public override double Square()
        {
            double square = side * side;
            Console.WriteLine($"\nПлощадь квадрата = {square}");
            return square;
        }
        //поворот квадрата
        public void Rotate()
        {
            Console.WriteLine($"\nКвадрат со стороной {side} повернут на 90 градусов");
        }
        //Вывод стороны кводрата на экран
        public double Side()
        {
            Console.WriteLine($"\nСтороны квадрата = {side}");
            return side;
        }
    }
}
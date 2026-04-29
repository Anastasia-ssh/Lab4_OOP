using System;
using System.Collections.Generic;
using System.Linq;

namespace Task3
{
    public interface IShape
    {
        double GetArea();
        double GetPerimeter();
        void Draw();
    }

    // Круг
    class Circle : IShape
    {
        private double _radius;

        public Circle(double radius)
        {
            _radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * _radius * _radius;
        }

        public double GetPerimeter()
        {
            return 2 * Math.PI * _radius;
        }

        public void Draw()
        {
            Console.WriteLine($"Круг (радиус: {_radius})");
        }
    }

    // Прямоугольник
    class Rectangle : IShape
    {
        private double _width;
        private double _height;

        public Rectangle(double width, double height)
        {
            _width = width;
            _height = height;
        }

        public double GetArea()
        {
            return _width * _height;
        }

        public double GetPerimeter()
        {
            return 2 * (_width + _height);
        }

        public void Draw()
        {
            Console.WriteLine($"Прямоугольник ({_width} x {_height})");
        }
    }

    // Треугольник
    class Triangle : IShape
    {
        private double _sideA;
        private double _sideB;
        private double _sideC;

        public Triangle(double a, double b, double c)
        {
            _sideA = a;
            _sideB = b;
            _sideC = c;
        }

        public double GetArea()
        {
      
            double p = (_sideA + _sideB + _sideC) / 2;  
            return Math.Sqrt(p * (p - _sideA) * (p - _sideB) * (p - _sideC));
        }

        public double GetPerimeter()
        {
            return _sideA + _sideB + _sideC;
        }

        public void Draw()
        {
            Console.WriteLine($"Треугольник (стороны: {_sideA}, {_sideB}, {_sideC})");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<IShape> shapes = new List<IShape>
            {
                new Circle(5),
                new Circle(3),
                new Rectangle(4, 6),
                new Rectangle(2, 8),
                new Triangle(3, 4, 5),
                new Triangle(5, 5, 6)
            };

            Console.WriteLine("ВСЕ ФИГУРЫ");
            foreach (IShape shape in shapes)
            {
                shape.Draw();
                Console.WriteLine($"Площадь: {shape.GetArea():F2}");
                Console.WriteLine($"Периметр: {shape.GetPerimeter():F2}");
                Console.WriteLine();
            }

            // Сортировка по площади
            shapes = shapes.OrderBy(s => s.GetArea()).ToList();

            Console.WriteLine("СОРТИРОВКА ПО ПЛОЩАДИ");
            foreach (IShape shape in shapes)
            {
                shape.Draw();
                Console.WriteLine($"Площадь: {shape.GetArea():F2}");
                Console.WriteLine($"Периметр: {shape.GetPerimeter():F2}");
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}

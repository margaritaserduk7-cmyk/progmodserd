using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp9
{
    public interface IShape
    {
        string Name { get; }
        double Area();
        double Perimeter();
    }

    // Отдельная «способность» — её могут иметь не все фигуры
    public interface IScalable
    {
        void Scale(double factor);
    }

    // Класс реализует сразу два интерфейса
    public class Circle : IShape, IScalable
    {
        public string Name => "Круг";
        public double Radius { get; private set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area() => Math.PI * Radius * Radius;
        public double Perimeter() => 2 * Math.PI * Radius;
        public void Scale(double factor) => Radius *= factor;
    }
   // Прямоугольник масштабировать не умеет — реализует только IShape
    public class RectangleI : IShape
    {
        public string Name => "Прямоугольник";
        public double Width { get; }
        public double Height { get; }

        public RectangleI(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area() => Width * Height;
        public double Perimeter() => 2 * (Width + Height);
    }

}
    


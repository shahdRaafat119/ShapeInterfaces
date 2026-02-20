using System;

namespace ShapeLab
{
    public interface IShape
    {
        double Area { get; }
        void DisplayShapeInfo();
    }
    public interface ICircle : IShape
    {
        double Radius { get; }
    }
    public interface IRectangle : IShape
    {
        double Width { get; }
        double Height { get; }
    }
    public class Circle : ICircle
    {
        public double Radius { get; private set; }

        public double Area
        {
            get { return Math.PI * Radius * Radius; }
        }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle - Radius: {Radius}, Area: {Area:F2}");
        }
    }

    public class Rectangle : IRectangle
    {
        public double Width { get; private set; }
        public double Height { get; private set; }

        public double Area
        {
            get { return Width * Height; }
        }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle - Width: {Width}, Height: {Height}, Area: {Area}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IShape circle = new Circle(5);
            IShape rectangle = new Rectangle(4, 6);

            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();

            Console.ReadLine();
        }
    }
}
using System;

namespace AbstractShapesDemo.Models
{
    // Abstract base class
    public abstract class Shape
    {
        // Abstract method that must be implemented by derived classes
        public abstract double GetArea();

        // Virtual method with default implementation
        public virtual string GetShapeName()
        {
            return GetType().Name;
        }
    }

    // Derived class Circle
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            if (radius <= 0)
                throw new ArgumentException("Radius must be greater than zero.");
                
            Radius = radius;
        }

        // Implementing the abstract method
        public override double GetArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }
    }

    // Derived class Rectangle
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Width and height must be greater than zero.");
                
            Width = width;
            Height = height;
        }

        // Implementing the abstract method
        public override double GetArea()
        {
            return Width * Height;
        }
    }
}

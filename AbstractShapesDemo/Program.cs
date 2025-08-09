using AbstractShapesDemo.Models;

// Demonstrate abstract classes and methods
Console.WriteLine("Demonstrating Abstract Classes and Methods:");
Console.WriteLine("---------------------------------------");

try
{
    // Create instances of Circle and Rectangle
    Circle circle = new Circle(5.0);
    Rectangle rectangle = new Rectangle(4.0, 6.0);

    // Create an array of Shape references
    Shape[] shapes = new Shape[] { circle, rectangle };

    // Display the area of each shape
    foreach (var shape in shapes)
    {
        Console.WriteLine($"{shape.GetShapeName()}:");
        Console.WriteLine($"Area: {shape.GetArea():F2} square units");
        Console.WriteLine();
    }

    // Demonstrate polymorphism with the Shape base class
    Console.WriteLine("Using Shape references:");
    Console.WriteLine("----------------------");
    
    Shape shape1 = new Circle(3.0);
    Shape shape2 = new Rectangle(5.0, 7.0);
    
    Console.WriteLine($"Shape 1: {shape1.GetShapeName()}, Area: {shape1.GetArea():F2}");
    Console.WriteLine($"Shape 2: {shape2.GetShapeName()}, Area: {shape2.GetArea():F2}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

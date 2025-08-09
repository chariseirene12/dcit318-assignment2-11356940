using System;

namespace InterfaceDemo.Models
{
    // Interface definition
    public interface IMovable
    {
        // Interface method (implicitly public)
        void Move();
        
        // Property (implicitly public)
        string Name { get; set; }
        
        // Default interface method (C# 8.0+)
        void DisplayMovement()
        {
            Console.WriteLine($"{Name} is getting ready to move...");
        }
    }

    // Class implementing IMovable
    public class Car : IMovable
    {
        public string Name { get; set; } = "Car";
        
        public void Move()
        {
            Console.WriteLine("Car is moving on the road");
        }
    }

    // Another class implementing the same interface
    public class Bicycle : IMovable
    {
        public string Name { get; set; } = "Bicycle";
        
        public void Move()
        {
            Console.WriteLine("Bicycle is pedaling on the bike lane");
        }
        
        // Explicit interface implementation
        void IMovable.DisplayMovement()
        {
            Console.WriteLine("Checking bicycle gears before moving...");
        }
    }
    
    // A third class implementing the interface
    public class Drone : IMovable
    {
        public string Name { get; set; } = "Drone";
        
        public void Move()
        {
            Console.WriteLine("Drone is flying in the air");
        }
        
        // Using the default implementation of DisplayMovement
    }
}

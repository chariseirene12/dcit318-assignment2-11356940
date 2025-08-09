using InterfaceDemo.Models;

// Demonstrate interfaces
Console.WriteLine("Demonstrating Interfaces in C#");
Console.WriteLine("----------------------------");

// Create instances of classes that implement IMovable
IMovable car = new Car();
IMovable bicycle = new Bicycle();
IMovable drone = new Drone();

// Call methods through interface references
Console.WriteLine("\nMoving vehicles:");
Console.WriteLine("---------------");

MoveVehicle(car);
MoveVehicle(bicycle);
MoveVehicle(drone);

// Demonstrate polymorphism with a collection of IMovable objects
Console.WriteLine("\nMoving all vehicles in a collection:");
Console.WriteLine("---------------------------------");

IMovable[] vehicles = { new Car(), new Bicycle(), new Drone() };

foreach (var vehicle in vehicles)
{
    Console.Write($"{vehicle.Name}: ");
    vehicle.Move();
    
    // Call the default interface method
    vehicle.DisplayMovement();
    
    // Try to cast to specific type for type-specific behavior
    if (vehicle is Bicycle b)
    {
        Console.WriteLine("  - This bicycle is ready for a long ride!");
    }
    
    Console.WriteLine();
}

// Helper method that accepts any IMovable object
static void MoveVehicle(IMovable vehicle)
{
    Console.WriteLine($"\n{vehicle.Name} is about to move:");
    vehicle.DisplayMovement();
    vehicle.Move();
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

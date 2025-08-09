using AnimalInheritanceDemo.Models;

// Create instances of Animal, Dog, and Cat
Animal genericAnimal = new Animal();
Dog dog = new Dog();
Cat cat = new Cat();

// Demonstrate method overriding
Console.WriteLine("Demonstrating Inheritance and Method Overriding:");
Console.WriteLine("-------------------------------------------");

// Call MakeSound on each instance
Console.Write("Generic animal says: ");
genericAnimal.MakeSound();

Console.Write("Dog says: ");
dog.MakeSound();

Console.Write("Cat says: ");
cat.MakeSound();

// Demonstrate polymorphism
Console.WriteLine("\nDemonstrating Polymorphism:");
Console.WriteLine("-------------------------");

// Create an array of Animal references
Animal[] animals = new Animal[] { new Animal(), new Dog(), new Cat() };

foreach (var animal in animals)
{
    Console.Write($"{animal.GetType().Name} says: ");
    animal.MakeSound();
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

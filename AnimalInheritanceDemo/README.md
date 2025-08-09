# Animal Inheritance Demo

This C# console application demonstrates the concept of inheritance and method overriding in object-oriented programming.

## Features

- Base `Animal` class with a virtual `MakeSound()` method
- Derived `Dog` class that overrides `MakeSound()` to print "Bark"
- Derived `Cat` class that overrides `MakeSound()` to print "Meow"
- Demonstration of polymorphism using an array of `Animal` references

## How to Run

1. Make sure you have .NET 6.0 or later installed
2. Navigate to the project directory in your terminal
3. Run the following command:
   ```
   dotnet run
   ```

## Output

The program will demonstrate method overriding and polymorphism by showing how different animal types respond to the `MakeSound()` method.

## Requirements

- .NET 6.0 SDK or later

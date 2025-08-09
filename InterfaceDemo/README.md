# Interface Demo

This C# console application demonstrates the concept of interfaces in object-oriented programming.

## Features

- `IMovable` interface with `Move()` method and `Name` property
- `Car` class implementing `IMovable` with its own movement behavior
- `Bicycle` class implementing `IMovable` with custom movement behavior
- `Drone` class showing default interface method implementation
- Demonstration of polymorphism using interface references
- Example of explicit interface implementation

## How to Run

1. Make sure you have .NET 6.0 or later installed
2. Navigate to the project directory in your terminal
3. Run the following command:
   ```
   dotnet run
   ```

## Output

The program will demonstrate interface implementation and polymorphism by showing how different vehicles implement the `IMovable` interface.

## Requirements

- .NET 6.0 SDK or later

## Key Concepts Demonstrated

- Interface definition and implementation
- Default interface methods (C# 8.0+)
- Explicit interface implementation
- Polymorphism through interfaces
- Type checking and pattern matching

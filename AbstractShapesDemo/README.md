# Abstract Shapes Demo

This C# console application demonstrates the concept of abstract classes and methods in object-oriented programming.

## Features

- Abstract `Shape` class with an abstract `GetArea()` method
- Derived `Circle` class that implements `GetArea()` to calculate the area of a circle
- Derived `Rectangle` class that implements `GetArea()` to calculate the area of a rectangle
- Demonstration of polymorphism using an array of `Shape` references
- Input validation to ensure positive dimensions

## How to Run

1. Make sure you have .NET 6.0 or later installed
2. Navigate to the project directory in your terminal
3. Run the following command:
   ```
   dotnet run
   ```

## Output

The program will demonstrate abstract classes and polymorphism by calculating and displaying the areas of different shapes.

## Requirements

- .NET 6.0 SDK or later

## Implementation Details

- The `Shape` class is declared as abstract with an abstract `GetArea()` method
- Both `Circle` and `Rectangle` inherit from `Shape` and provide their own implementation of `GetArea()`
- The program demonstrates polymorphism by storing different shape objects in a `Shape` array and calling their methods

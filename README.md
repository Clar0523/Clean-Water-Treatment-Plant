# Prelim Lab 02: Advanced Object-Oriented Programming and Robustness

# Clean Water Treatment Plant

**Name:** Clarens Lerwin S. Villalino

**Course:** BSIT 3.2

**Subject:** IT ELECTIVE 2

## Project Description

The Clean-Water Treatment Plant system is a C# Console Application designed to demonstrate advanced Object-Oriented Programming principles. 

The system simulates water filtration using two different filter types:
- Carbon Filter (removes physical debris)
- Chemical Filter (neutralizes harmful substances)

This project applies software design concepts such as abstraction, inheritance, encapsulation, polymorphism, and exception handling.


## OOP Concepts Implemented

# 1. Abstraction
An abstract base class WaterFilter defines common properties and methods shared by all filter types.

# 2. Inheritance
CarbonFilter and ChemicalFilter inherit from the WaterFilter class to reuse shared functionality.

# 3. Encapsulation
All class fields are private and accessed through public properties with validation logic.

# 4. Polymorphism
The ProcessWater() method is overridden in each subclass to provide specific filter behavior.

# 5. Exception Handling
- DivideByZeroException is handled during efficiency calculation.
- ArgumentException is used for invalid property values.
- The Main() method is wrapped in a try-catch-finally block to ensure robustness.

## Program Features

- Simulates water processing
- Calculates filtration efficiency
- Prevents invalid input
- Handles runtime exceptions safely
- Ensures controlled system shutdown

## Sample Output

Carbon Filter is removing physical debris...
Chemical Filter is neutralizing harmful substances...
Carbon Efficiency: 0.6
Error: No water has passed yet!
Chemical Efficiency: 0
System Shutdown

using System;

// ===============================
// ABSTRACT BASE CLASS
// Demonstrates Abstraction + Encapsulation
// ===============================
public abstract class WaterFilter
{
    // Private fields (Encapsulation)
    private string filterID = string.Empty;
    private int usageCount;

    // Public property with validation
    public string FilterID
    {
        get => filterID;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Filter ID cannot be empty.");

            filterID = value;
        }
    }

    public int UsageCount
    {
        get => usageCount;
        set
        {
            if (value < 0)
                throw new ArgumentException("Usage count cannot be negative.");

            usageCount = value;
        }
    }

    // Constructor
    public WaterFilter(string id, int usage)
    {
        FilterID = id;
        UsageCount = usage;
    }

    // Abstract method (Polymorphism)
    public abstract void ProcessWater();

    // Method with DivideByZeroException handling
    public double CalculateEfficiency(int waterPassed)
    {
        try
        {
            if (waterPassed == 0)
                throw new DivideByZeroException();

            return (double)UsageCount / waterPassed;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: No water has passed yet!");
            return 0;
        }
    }
}

// ===============================
// Carbon Filter (Inheritance)
// ===============================
public class CarbonFilter : WaterFilter
{
    private int debrisLevel;

    public int DebrisLevel
    {
        get => debrisLevel;
        set
        {
            if (value < 0)
                throw new ArgumentException("Debris level cannot be negative.");

            debrisLevel = value;
        }
    }

    public CarbonFilter(string id, int usage, int debris)
        : base(id, usage)
    {
        DebrisLevel = debris;
    }

    public override void ProcessWater()
    {
        Console.WriteLine("Carbon Filter is removing physical debris...");
        DebrisLevel -= 5;
        UsageCount++;
    }
}

// ===============================
// Chemical Filter (Inheritance)
// ===============================
public class ChemicalFilter : WaterFilter
{
    private int chemicalLevel;

    public int ChemicalLevel
    {
        get => chemicalLevel;
        set
        {
            if (value < 0)
                throw new ArgumentException("Chemical level cannot be negative.");

            chemicalLevel = value;
        }
    }

    public ChemicalFilter(string id, int usage, int chemical)
        : base(id, usage)
    {
        ChemicalLevel = chemical;
    }

    public override void ProcessWater()
    {
        Console.WriteLine("Chemical Filter is neutralizing harmful substances...");
        ChemicalLevel -= 10;
        UsageCount++;
    }
}

// ===============================
// PROGRAM ENTRY POINT
// ===============================
public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            // Polymorphism
            WaterFilter carbon = new CarbonFilter("CF-001", 2, 50);
            WaterFilter chemical = new ChemicalFilter("CH-001", 1, 80);

            carbon.ProcessWater();
            chemical.ProcessWater();

            Console.WriteLine("Carbon Efficiency: " +
                carbon.CalculateEfficiency(5));

            Console.WriteLine("Chemical Efficiency: " +
                chemical.CalculateEfficiency(0));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Input Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("System Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("System Shutdown");
        }
    }
}
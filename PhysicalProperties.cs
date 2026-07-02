using System;

// The 'PhysicalProperties' class stores the physical properties associated with the
// chemical element

public class PhysicalProperties
{
    public double AtomicRadius { get; set; }
    public double Electronegativity { get; set; }
    public double FirstIonizationEnergy {get; set;}
    public double ElectronAffinity { get; set; }
    public double BoilingPoint { get; set; }
    public double MeltingPoint { get; set; }

    // Constructor to Initialize all physical property values
    public PhysicalProperties(
        double atomicRadius,
        double electronegativity,
        double electronAffinity,
        double boilingPoint,
        double meltingPoint)
    {
        AtomicRadius = atomicRadius;
        Electronegativity = electronegativity;
        ElectronAffinity = electronAffinity;
        BoilingPoint = boilingPoint;
        MeltingPoint = meltingPoint;
    } 

    // Displays the physical properties of the element
    public void DisplayPhysicalProperties()
    {
        Console.WriteLine("===== Physical Properties =====");
        Console.WriteLine($"Atomic Radius: {AtomicRadius}");
        Console.WriteLine($"Electronegativity: {Electronegativity}");
        Console.WriteLine($"Electron Affinity: {ElectronAffinity}");
        Console.WriteLine($"Boiling Point: {BoilingPoint}");
        Console.WriteLine($"Melting Point: {MeltingPoint}");
        Console.WriteLine();
    }
}
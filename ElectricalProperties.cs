using System;

// The 'ElectricalProperties' class stores the electrical characterisitics associated with the
// chemical element

public class ElectricalProperties
{
    public double Conductivity { get; set; }
    public double Resistivity { get; set; }
    public double Permeability { get; set; }
    public double Permittivity { get; set; }

    // Constructor to initialize all the electrical property values
    public ElectricalProperties(
        double conductivity,
        double resistivity,
        double permeability,
        double permittivity)
    {
        Conductivity = conductivity;
        Resistivity = resistivity;
        Permeability = permeability;
        Permittivity = permittivity;
    }

    // Displays the electrical properties of the element
    public void DisplayElectricalProperties()
    {
        Console.WriteLine("===== Electrical Properties =====");
        Console.WriteLine($"Conductivity: {Conductivity}");
        Console.WriteLine($"Resistivity: {Resistivity}");
        Console.WriteLine($"Permeability: {Permeability}");
        Console.WriteLine($"Permittivity: {Permittivity}");
        Console.WriteLine();

    }

}
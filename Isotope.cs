using System;

// The 'Isotope' class represents a specific isotope of an element

// Isotopes are forms of the same element that have the same atomic number but different
// but different atomic masses due to different numbers of neutrons in their nuclei

public class Isotope
{
    public string IsotopeName { get; set;}
    public int MassNumber { get; set;}
    public double AtomicMass { get; set;}
    public double MassInAMU { get; set;}
    public double NaturalAbunduce { get; set;}
    public string Stability { get; set;}
    public int NeutronCount { get; set;}

    // Constructor to initialize the isotope information
    public Isotope(
        string isotopeName,
        int massNumber,
        int neutronCount,
        double atomicMass,
        double massInAMU,
        double naturalAbundance,
        string stability)
    {
        IsotopeName = isotopeName;
        MassNumber = massNumber;
        AtomicMass = atomicMass;
        NeutronCount = neutronCount;
        MassInAMU = massInAMU;
        NaturalAbunduce = naturalAbundance;
        Stability = stability;
    }

    // Displays the isotope information in a readable format
    public void DisplayIsotopeInfo()
    {
        Console.WriteLine("===== Isotope Information =====");
        Console.WriteLine($"Isotope Name: {IsotopeName}");
        Console.WriteLine($"Mass Number: {MassNumber}");
        Console.WriteLine($"Atomic Mass: {AtomicMass}");
        Console.WriteLine($"Mass in AMU: {MassInAMU}");
        Console.WriteLine($"Natural Abundance: {NaturalAbunduce}%");
        Console.WriteLine($"Stability: {Stability}");
        Console.WriteLine();
    }

}
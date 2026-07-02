using System;
using System.Collections.Generic;

// Element class is going to be the Parent class for all chemical elements
// The child classes here are
// i)   MetalElement
// ii)  NonMetalElement
// iii) MetalloidElement
// The above mentioned 3 child classes are going to inherit from this Element class

public abstract class Element : IDisplayable
{
    public int AtomicNumber { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
    public int MassNumber { get; set; }
    public int NeutronCount { get; set; }

    public string GroupName { get; set; }
    public double AtomicMass { get; set; }
    public int Group { get; set; }
    public int Period { get; set; }
    public string Classification { get; set; }
    public string NaturalState { get; set; }

    public PhysicalProperties PhysicalProperties { get; set; }
    public ElectricalProperties ElectricalProperties { get; set; }
    public ElectronConfiguration ElectronConfiguration { get; set; }
    public List<Isotope> Isotopes { get; set;}

    // Constructor to initialize the main information for an element
    public Element(
        int atomicNumber,
        string name,
        string symbol,
        int massNumber,
        string groupName,
        double atomicMass,
        int group,
        int period,
        string classification,
        string naturalState)
    {
        AtomicNumber = atomicNumber;
        Name = name;
        Symbol = symbol;
        MassNumber = massNumber;
        AtomicMass = atomicMass;
        Group = group;
        Period = period;
        Classification = classification;
        NaturalState = naturalState;

        GroupName = groupName;
        
        //Calculates the Neutron Count automatically
        NeutronCount = CalculateNeutrons();
        Isotopes = new List<Isotope>();

    }
    // Returns the atomic number.
    public int GetAtomicNumber()
    {
        return AtomicNumber;
    }

    // Returns the element name.
    public string GetName()
    {
        return Name;
    }

    // Returns the element symbol.
    public string GetSymbol()
    {
        return Symbol;
    }

    // Calculates the number of neutrons.
    public int CalculateNeutrons()
    {
        return MassNumber - AtomicNumber;
    }

    // Returns the classification of the element.
    // Child classes may override this method.
    public virtual string GetClassification()
    {
        return Classification;
    }

    // Returns conductivity information.
    // Child classes should override this method.
    public virtual string GetConductivity()
    {
        return "Unknown";
    }


    // Displays the most important element information
    public virtual void DisplayBasicInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Symbol: {Symbol}");
        Console.WriteLine($"Atomic Number: {AtomicNumber}");
        Console.WriteLine($"Atomic Mass: {AtomicMass}");
        Console.WriteLine($"Classification: {Classification}");
    }

    // Displays the complete information of the element
    public virtual void DisplayDetailedInfo()
    {
        DisplayBasicInfo();

        Console.WriteLine($"Group: {Group}");
        Console.WriteLine($"Period: {Period}");
        Console.WriteLine($"Natural State: {NaturalState}");

        PhysicalProperties?.DisplayPhysicalProperties();
        ElectricalProperties?.DisplayElectricalProperties();
        ElectronConfiguration?.DisplayConfiguration();

        DisplayIsotopes();

    }

    // Adds the information of the isotopes of the elements.
    public void AddIsotope(Isotope isotope)
    {
        Isotopes.Add(isotope);
    }

    // Displays all isotopes connected to the selected element
    public void DisplayIsotopes()
    {
        if (Isotopes.Count == 0)
        {
            Console.WriteLine("There is no information availabe for the element you have chosen.");
            return;
        }

        Console.WriteLine("===== Isotopes =====");
        foreach (Isotope isotope in Isotopes)
        {
            isotope.DisplayIsotopeInfo();
        }
    }


}
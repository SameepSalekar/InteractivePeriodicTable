using System;

// The 'NonMetalElement' class represents the elements that are classified as non-metals
// This class inherits all common element information from the 'Element' class
// and then proceeds to add the behaviors that are specific to the non-metallic elements

public class NonMetalElement : Element
{

    public double BondLength { get; set; }
    public int AtomsBonded { get; set; }
    // Constructor that passes the common element information to the 'Element' parent class
    public NonMetalElement(
        int atomicNumber,
        string name,
        string symbol,
        int massNumber,
        string groupName,
        double atomicMass,
        int group,
        int period,
        string naturalState,
        double bondLenght,
        int atomsBonded)
        : base(atomicNumber, name, symbol, massNumber, groupName, atomicMass, group, period, 
        "Nonmetal", naturalState)
    {
        BondLength = bondLenght;
        AtomsBonded = atomsBonded;
    }  
    public double CalculateAtomicRadius()
    {
        return BondLength / 2;
    }

    public override string GetClassification()
    {
        return "Nonmetal";
    }

    public override string GetConductivity()
    {
        return "Low conductivity";
    }
    // Displays the basic information of the nonmetal
    public override void DisplayBasicInfo()
    {
        Console.WriteLine("===== Nonmetal Element =====");
        base.DisplayBasicInfo();
    }

    // Displays the detailed information of the nonmetal
    public override void DisplayDetailedInfo()
    {
        Console.WriteLine("===== Detailed Information of the Nonmetal Element =====");
        
        base.DisplayDetailedInfo();

        Console.WriteLine("Properties:");
        Console.WriteLine("(i)   Generally poor conductors of heat and electricity");
        Console.WriteLine("(ii)  Are often brittle when they are in a solid state");
        Console.WriteLine("(iii) May exist as a solid, liquid, or gas.");
    }

}
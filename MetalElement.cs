using System;

// The 'MetalElement' class represents the elements that are classified as Metals
// This class inherits all common element information from the 'Element' class
// and then proceeds to add the behaviors that are specific to the metallic elements

public class MetalElement : Element
{
    // Constructor that passes the common element information to the 'Element' parent class
    public MetalElement(
        int atomicNumber,
        string name,
        string symbol,
        int massNumber,
        string groupName,
        double atomicMass,
        int group,
        int period,
        string naturalState)
        : base(atomicNumber, name, symbol, massNumber, groupName, atomicMass, group, period, 
        "Metal", naturalState)
    {
    }
    // Returns the classification of this element.
    public override string GetClassification()
    {
        return "Metal";
    }

    // Returns conductivity information for metals.
    public override string GetConductivity()
    {
        return "High conductivity";
    }


    // Displays the basic information of the metal
    public override void DisplayBasicInfo()
    {
        Console.WriteLine("===== Metal Element =====");

        base.DisplayBasicInfo();
    }

    // Displays the detailed information of the metal
    public override void DisplayDetailedInfo()
    {
        Console.WriteLine("===== Detailed Information of the Metal Element =====");
        
        base.DisplayDetailedInfo();

        Console.WriteLine("Properties:");
        Console.WriteLine("(i)   Typically good conductors of heat and electricity");
        Console.WriteLine("(ii)  Usually malleable and ductile");
        Console.WriteLine("(iii) Are often lustrous in appearance");
    }
}
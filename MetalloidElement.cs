using System;

// The 'MetalloidElement' class represents the elements that are classified as metalloids
// This class inherits all common element information from the 'Element' class
// and then proceeds to add the behaviors that are specific to the metalloid elements

// Metalloid elements contain the properties of both metals and non-metals

public class MetalloidElement : Element
{
    public MetalloidElement(
        int atomicNumber,
        string name,
        string symbol,
        int massNumber,
        string groupName,
        double atomicMass,
        int group,
        int period,
        string naturalState): base(atomicNumber,name,symbol,massNumber,groupName,atomicMass,group,period,"Metalloid",naturalState)
    {
    }

    public override string GetClassification()
    {
        return "Metalloid";
    }

    public override string GetConductivity()
    {
        return "Semiconductor";
    }

    // Displays the basic information of the metalloid
    public override void DisplayBasicInfo()
    {
        Console.WriteLine("===== Metalloid Element =====");
        base.DisplayBasicInfo();
    }

    // Displays the detailed information of the metalloid
    public override void DisplayDetailedInfo()
    {
        Console.WriteLine("===== Detailed Information of the Metalloid Element =====");
        
        base.DisplayDetailedInfo();

        Console.WriteLine("Properties:");
        Console.WriteLine("(i)   Has the characteristics of both metal and nonmetal");
        Console.WriteLine("(ii)  Often behaves as a semiconductor");
        Console.WriteLine("(iii) Its electrical conductivity may vary with the conditions.");
    }
}
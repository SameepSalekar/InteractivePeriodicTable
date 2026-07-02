using System;
using System.Collections.Generic;

// 'Periodic Table' class manages all elements in the periodic table and provides methods
// for searching, displaying, and highlighting the elements

public class PeriodicTable
{
    // Stores all the elements in the periodic table
    public List<Element> Elements {get; set;}

    // Handles the element searching
    public SeacrchManager SeacrchManager {get; set;}

    // Stores the currently selected element.
    public Element SelectedElement { get; set; }

    // Constructor to initialize the periodic table
    public PeriodicTable()
    {
        Elements = new List<Element>();
        SeacrchManager = new SeacrchManager();
        SelectedElement = null;
    }

    // Adds an element to the periodic table
    public void AddElement(Element element)
    {
        Elements.Add(element);
    }

    // Displays all elements currently stored.
    public void DisplayPeriodicTable()
    {
        Console.WriteLine("===== Periodic Table =====");

        foreach (Element element in Elements)
        {
            Console.WriteLine(
                $"{element.AtomicNumber}: {element.Symbol} - {element.Name}");
        }

        Console.WriteLine();
    }

    // Selects an element by name.
    public void SelectElement(string name)
    {
        SelectedElement = SeacrchManager.SearchByName(Elements, name);

        if (SelectedElement != null)
        {
            Console.WriteLine($"Selected Element: {SelectedElement.Name}");
        }
        else
        {
            Console.WriteLine("Element not found.");
        }

        Console.WriteLine();
    }
    // Displays information about the currently selected element.
    public void DisplaySelectedElement()
    {
        if (SelectedElement == null)
        {
            Console.WriteLine("No element selected.");
            Console.WriteLine();
            return;
        }

        SelectedElement.DisplayDetailedInfo();
    }

    // Highlights all elements belonging to a specific group.
    public void HighlightGroup(string groupName)
    {
        Console.WriteLine($"===== Group: {groupName} =====");

        bool found = false;

        foreach (Element element in Elements)
        {
            if (element.GroupName.Equals(
                groupName,
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    $"{element.Symbol} - {element.Name}");

                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("No elements found in that group.");
            
        }

        Console.WriteLine();
    }

    // Highlights all elements belonging to a specific period.
    public void HighlightPeriod(int period)
    {
        Console.WriteLine($"===== Period {period} =====");

        bool found = false;

        foreach (Element element in Elements)
        {
            if (element.Period == period)
            {
                Console.WriteLine(
                    $"{element.Symbol} - {element.Name}");

                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("No elements are found in that period");    
        }

        Console.WriteLine();
    }

    // Clears any selected elements
    public void ClearHighlights()
    {
        SelectedElement = null;
        Console.WriteLine("Highlights are cleared.");
        Console.WriteLine();
    }

    // Searches using a general query
    public Element Search(string query)
    {
        return SeacrchManager.Search(Elements,query);
    }




}
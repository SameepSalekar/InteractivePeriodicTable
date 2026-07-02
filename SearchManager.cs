using System;
using System.Collections.Generic;

// The 'SearchManager' class handles searching for elements inside the periodic table

public class SeacrchManager
{
    // Searches for an element by its name.
    public Element SearchByName(List<Element> elements, string name)
    {
        foreach (Element element in elements)
        {
            if (element.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return element;
            }
        }
        return null;
    }

    // Searches the element by its chemical symbol
    public Element SearchBySymbol(List <Element> elements, string symbol)
    {
        foreach (Element element in elements)
        {
            if (element.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase))
            {
                return element;
            }
        }
        return null;
    }

    // Searches for an element by its atomic number
    public Element SearchByAtomicNumber(List <Element> elements, int atomicNumber)
    {
        foreach (Element element in elements)
        {
            if (element.AtomicNumber == atomicNumber)
            {
                return element;
            }
        }
        return null;
    }


    // General Search Method, to check whether the user's input matches the element's
    // name, symbol, or atomic number

    public Element Search(List<Element> elements, string query)
    {
        // TRY searching by atomic number
        if (int.TryParse(query, out int atomicNumber))
        {
            return SearchByAtomicNumber(elements, atomicNumber);
        } 

        // TRY searching by name
        Element foundByName = SearchByName(elements, query);
        if (foundByName != null)
        {
            return foundByName;
        }

        // TRY searching by symbol
        return SearchBySymbol(elements, query);

    }




}
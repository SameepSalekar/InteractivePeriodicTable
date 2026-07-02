using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class MolarMassResult 
{
    public double TotalMolarMass { get; set; }
    public Dictionary<string, double> ElementMasses { get; set; } = new Dictionary<string, double>();
    public Dictionary<string, double> ElementPercentages { get; set; } = new Dictionary<string, double>();

    public double NonHydrateMass { get; set; }
    public double HydrateWaterMass { get; set; }
    public double NonHydratePercentage { get; set; }
    public double HydrateWaterPercentage { get; set; }
}

public class MolarMassCalculator
{
    private PeriodicTable table;

    public MolarMassCalculator(PeriodicTable periodicTable)
    {
        table = periodicTable;
    }

    public MolarMassResult Calculate(string formula)
    {
        formula = NormalizeFormula(formula);

        MolarMassResult result = new MolarMassResult();

        string[] hydrateParts = formula.Split('.');

        
        Dictionary<string, double> nonHydrateElements = ParseCompoundPart(hydrateParts[0]);
        result.NonHydrateMass = nonHydrateElements.Values.Sum();

        AddElementMasses(result.ElementMasses, nonHydrateElements);

        
        if (hydrateParts.Length > 1)
        {
            Dictionary<string, double> hydrateElements = ParseCompoundPart(hydrateParts[1]);
            result.HydrateWaterMass = hydrateElements.Values.Sum();

            AddElementMasses(result.ElementMasses, hydrateElements);
        }

        result.TotalMolarMass = result.ElementMasses.Values.Sum();

        foreach (var pair in result.ElementMasses)
        {
            result.ElementPercentages[pair.Key] =
                (pair.Value / result.TotalMolarMass) * 100.0;
        }

        if (result.TotalMolarMass > 0)
        {
            result.NonHydratePercentage =
                (result.NonHydrateMass / result.TotalMolarMass) * 100.0;

            result.HydrateWaterPercentage =
                (result.HydrateWaterMass / result.TotalMolarMass) * 100.0;
        }

        return result;
    }

    private Dictionary<string, double> ParseCompoundPart(string formula)
    {
        int index = 0;
        int coefficient = ReadNumber(formula, ref index);

        if (coefficient == 0)
            coefficient = 1;

        Dictionary<string, double> elementMasses = ParseFormula(formula, ref index);

        foreach (string symbol in elementMasses.Keys.ToList())
        {
            elementMasses[symbol] *= coefficient;
        }

        return elementMasses;
    }

    private Dictionary<string, double> ParseFormula(string formula, ref int index) 
    {
        Dictionary<string, double> elementMasses = new Dictionary<string, double>();

        while (index < formula.Length)
        {
            char current = formula[index];

            if (current == ')')
                break;

            if (current == '(')
            {
                index++;

                Dictionary<string, double> groupMasses = ParseFormula(formula, ref index);

                if (index < formula.Length && formula[index] == ')')
                    index++;

                int subscript = ReadNumber(formula, ref index);

                if (subscript == 0)
                    subscript = 1;

                foreach (var pair in groupMasses)
                {
                    AddMass(elementMasses, pair.Key, pair.Value * subscript);
                }

                continue;
            }

            if (char.IsUpper(current))
            {
                string symbol = ReadElementSymbol(formula, ref index);

                Element element = table.Search(symbol);

                if (element == null || element.Symbol != symbol)
                {
                    throw new Exception($"Invalid element symbol: {symbol}");
                }

                int subscript = ReadNumber(formula, ref index);

                if (subscript == 0)
                    subscript = 1;

                double mass = element.AtomicMass * subscript;

                AddMass(elementMasses, symbol, mass);

                continue;
            }

            throw new Exception($"Invalid character in formula: {current}");
        }

        return elementMasses;
    }

    private void AddMass(Dictionary<string, double> masses, string symbol, double mass)
    {
        if (!masses.ContainsKey(symbol))
            masses[symbol] = 0;

        masses[symbol] += mass;
    }

    private void AddElementMasses(Dictionary<string, double> main, Dictionary<string, double> added)
    {
        foreach (var pair in added)
        {
            AddMass(main, pair.Key, pair.Value);
        }
    }

    private string ReadElementSymbol(string formula, ref int index)
    {
        StringBuilder symbol = new StringBuilder();

        symbol.Append(formula[index]);
        index++;

        if (index < formula.Length && char.IsLower(formula[index]))
        {
            symbol.Append(formula[index]);
            index++;
        }

        return symbol.ToString();
    }

    private int ReadNumber(string formula, ref int index)
    {
        StringBuilder number = new StringBuilder();

        while (index < formula.Length && char.IsDigit(formula[index]))
        {
            number.Append(formula[index]);
            index++;
        }

        if (number.Length == 0)
            return 0;

        return int.Parse(number.ToString());
    }

    private string NormalizeFormula(string formula) 
    {
        return formula
            .Replace("⋅", ".")
            .Replace("₂", "2")
            .Replace("₃", "3")
            .Replace("₄", "4")
            .Replace("₅", "5")
            .Replace("₆", "6")
            .Replace("₇", "7")
            .Replace("₈", "8")
            .Replace("₉", "9")
            .Replace("₀", "0")
            .Replace("₁", "1");
    }
}
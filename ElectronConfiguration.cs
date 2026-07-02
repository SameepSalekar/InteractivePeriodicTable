using System;
using System.Collections.Generic;

// 'ElectronConfiguration' class stores how electrons are arranged inside an atom.

// This class connects to the following classes:
// (i)  Orbital.cs:    To provide the orbital-level information
// (ii) ShellChart.cs: To provide the shell-level electron distribution 

public class ElectronConfiguration
{
    public string Configuration { get; set; }
    public string NobleGasConfiguration { get; set; }
    public int ValenceElectrons { get; set; }
    public double EffectiveNuclearCharge { get; set; }
    public List<Orbital> Orbitals { get; set; }

    public ShellChart ShellChart { get; set; }

    // Constructor to initialize the electronic configuration of the neutral element atom
    public ElectronConfiguration(string configuration, string noblegasConfiguration, int valenceElectrons,
    double effectiveNuclearCharge)
    {
        Configuration = configuration;
        NobleGasConfiguration = noblegasConfiguration;
        ValenceElectrons = valenceElectrons;
        EffectiveNuclearCharge = effectiveNuclearCharge;

        Orbitals = new List<Orbital>();
        ShellChart = new ShellChart();
    }

    // Adds an orbital to this electronic configuration
    public void AddOrbital(Orbital orbital)
    {
        Orbitals.Add(orbital);
    }

    // Sets the shell chart to be connected to this electronic configuration
    public void SetShellChart(ShellChart shellChart)
    {
        ShellChart = shellChart;
    }

    // Displays the written electronic configuration
    public void DisplayConfiguration()
    {
        Console.WriteLine("===== Electronic Configuration =====");
        Console.WriteLine($"Configuration: {Configuration}");
        Console.WriteLine($"Noble Gas Configuration: {NobleGasConfiguration}");
        Console.WriteLine($"Valence Electrons: {ValenceElectrons}");
        Console.WriteLine($"Effective Nuclear Charge: {EffectiveNuclearCharge} kJ/mol");
        Console.WriteLine();

        if (Orbitals.Count == 0)
        {
            Console.WriteLine("No orbital information available.");
        }
        else
        {
            Console.WriteLine("Orbitals:");
            foreach (Orbital orbital in Orbitals)
            {
                orbital.DisplayOrbitalInfo();
            }
        }
        
        DisplayShellChart();
    }

    // Displays the shell chart for the element
    public void DisplayShellChart()
    {
        if (ShellChart == null)
        {
            Console.WriteLine("No shell chart available.");
            return;
        }
        ShellChart.DisplayShellChart();
    }
}
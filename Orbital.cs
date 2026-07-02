using System;

// The 'Orbital' class represents a single atomic orbital.
// Each orbital stores the following:
// (i)   Quantum Number Information
// (ii)  Orbital Shape
// (iii) 3D Graph

public class Orbital
{
    public int PrincipleQuantumNumber { get; set; }
    public int AngularMomentumQuantumNumber { get; set; }
    public int MagneticQuantumNumber { get; set; }
    public string Shape { get; set; }

    public Orbital3DGraph Graph { get; set; }

    // Constructor to initialize the orbital information
    public Orbital(
        int principleQuantumNumber,
        int angularMomentumQuantumNumber,
        int magneticQuantumNumber,
        string shape,
        Orbital3DGraph graph)
    {
        PrincipleQuantumNumber = principleQuantumNumber;
        AngularMomentumQuantumNumber = angularMomentumQuantumNumber;
        MagneticQuantumNumber = magneticQuantumNumber;
        Shape = shape;
        Graph = graph;
    }

    // Displays the orbital information and the details of its 3D Graph
    public void DisplayOrbitalInfo()
    {
        Console.WriteLine("===== Orbital Information =====");
        Console.WriteLine($"Principle Quantum Number (n): {PrincipleQuantumNumber}");
        Console.WriteLine($"Angular Momentum Quantum Number (l): {AngularMomentumQuantumNumber}");
        Console.WriteLine($"Magnetic Quantum Number (m): {MagneticQuantumNumber}");
        Console.WriteLine($"Shape: {Shape}");
        
        Graph?.DisplayGraph();
        Console.WriteLine();
    }
}
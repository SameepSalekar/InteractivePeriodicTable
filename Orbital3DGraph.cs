using System;

// 'Orbital3DGraph' represents the 3D visual model connected to an atomic orbital

public class Orbital3DGraph
{
    public string GraphName { get; set; }
    public string Description{ get; set; }

    // Contructor to initialize the graph information
    public Orbital3DGraph(string graphName, string description)
    {
        GraphName = graphName;
        Description = description;
    }

    // Displays the information about the orbital's 3D graph
    public void DisplayGraph()
    {
        Console.WriteLine("===== Orbital Structure =====");
        Console.WriteLine($"Graph Name: {GraphName}");
        Console.WriteLine($"Description: {Description}");
    }
} 
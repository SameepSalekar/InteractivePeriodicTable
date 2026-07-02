using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

// The 'ShellChart' class represents the distribution of electrons among the principal
// energy levels
//
// EXAMPLE:
//
// Element: Oxygen
// Shell 1 -> 2 electrons
// Shell 2 -> 6 electrons
//
//
//
//
// This information is then used by the 'ElectronConfiguration' class to display a shell diagram

public class ShellChart
{
    // Stores the number of electrons in each shell
    public List<int>Shells { get; set; }

    // Constructor to initialize the shell collection.
    public ShellChart()
    {
        Shells = new List<int>();
    }

    // Constructor to allow the shell information to be provided during object creation
    public ShellChart(List<int> shells)
    {
        Shells = shells;
    }

    public void GeneralShellsFromAtomicNumber(int atomicNumber)
    {
        Shells.Clear();

        int[] shellCapacities = {2, 8, 18, 32, 32, 18, 8};

        int electronsLeft = atomicNumber;

        foreach (int capacity in shellCapacities)
        {
            if (electronsLeft <= 0)
                break;
            int electronsInShell = Math.Min(capacity, electronsLeft);
            Shells.Add(electronsInShell);
            electronsLeft -= electronsInShell;

        }
    }

    public void DrawShellChart(Graphics g, int width, int height)
    {
         if (Shells == null || Shells.Count == 0)
            return;

        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int centerX = width / 2;
        int centerY = height / 2;
        int nucleusSize = 38;

        int maxRadius = Math.Min(width, height) / 2 - 25;
        int shellSpacing = maxRadius / Shells.Count;

        g.FillEllipse(
            Brushes.LightCoral,
            centerX - nucleusSize / 2,
            centerY - nucleusSize / 2,
            nucleusSize,
            nucleusSize);
        
        g.DrawString(
            "+",
            new Font("Arial", 18, FontStyle.Bold),
            Brushes.White,
            centerX - 8,
            centerY - 14);

        for (int i = 0; i < Shells.Count; i++)
        {
            int radius = shellSpacing * (i + 1);

            g.DrawEllipse(
                Pens.SteelBlue,
                centerX - radius,
                centerY - radius,
                radius * 2,
                radius * 2);
        
            int electronCount = Shells[i];
            for (int j = 0; j < electronCount; j++)
            {
                double angle = 2 * Math.PI * j / electronCount;

                int electronX = centerX + (int)(radius * Math.Cos(angle));
                int electronY = centerY + (int)(radius * Math.Sin(angle));

                int electronSize = 12;

                g.FillEllipse(
                    Brushes.DodgerBlue,
                    electronX - electronSize / 2,
                    electronY - electronSize / 2,
                    electronSize,
                    electronSize);

                g.DrawString(
                    "-",
                    new Font("Arial", 10, FontStyle.Bold),
                    Brushes.White,
                    electronX - 4,
                    electronY - 9);
            }
        }
    }

    public void DisplayShellChart()
    {
        Console.WriteLine("===== Shell Chart =====");
        
        if (Shells == null || Shells.Count == 0)
        {
            Console.WriteLine("No Shell information available");
            return;
        }

        for(int i = 0; i < Shells.Count; i++)
        {
            Console.WriteLine($"Shell {i + 1}: {Shells[i]} electron(s)");
        }

        Console.WriteLine();
    }

}
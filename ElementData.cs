using System;
public static class ElementData
{
    public static PeriodicTable CreatePeriodicTable()
    {
        PeriodicTable table = new PeriodicTable();
        
        // Period 1

        table.AddElement(new NonMetalElement(1, "Hydrogen", "H", 1, "Nonmetal", 1.008, 1, 1, "Gas", 74.0, 2 ));
        table.AddElement(new NonMetalElement(2, "Helium", "He", 4, "Noble Gas", 4.0026, 18, 1, "Gas", 0.0, 1 ));

        // Period 2
        table.AddElement(new MetalElement(3, "Lithium", "Li", 7, "Alkali Metal", 6.94, 1, 2, "Solid" ));
        table.AddElement(new MetalElement(4, "Beryllium", "Be", 9, "Alkaline Earth Metal", 9.0112, 2, 2, "Solid" ));
        table.AddElement(new MetalloidElement(5, "Boron", "B", 11, "Boron Group", 10.81, 13, 2, "Solid" ));
        table.AddElement(new NonMetalElement(6, "Carbon", "C", 12, "Carbon Group", 12.011, 14, 2, "Solid" , 154.0, 2));
        table.AddElement(new NonMetalElement(7, "Nitrogen", "N", 14, "Pnictogen", 14.007, 15, 2, "Gas" , 121.0, 2));
        table.AddElement(new NonMetalElement(8, "Oxygen", "O", 16, "Chalcogen", 15.999, 16, 2, "Gas" , 142.0, 2));
        table.AddElement(new NonMetalElement(9, "Fluorine", "F", 19, "Halogen", 18.998, 17, 2, "Gas" , 142.0, 2));
        table.AddElement(new NonMetalElement(10, "Neon", "Ne", 20, "Noble Gas", 20.180, 18, 2, "Gas", 0.0, 1));
        
        // Period 3
        table.AddElement(new MetalElement(11, "Sodium", "Na", 23, "Alkali Metal", 22.990, 1, 3, "Solid"));
        table.AddElement(new MetalElement(12, "Magnesium", "Mg", 24, "Alkaline Earth Metal", 24.305, 2, 3, "Solid"));
        table.AddElement(new MetalElement(13, "Aluminium", "Al", 27, "Post-Transition Metal", 26.982, 13, 3, "Solid"));
        table.AddElement(new MetalloidElement(14, "Silicon", "Si", 28, "Carbon Group", 28.085, 14, 3, "Solid" ));
        table.AddElement(new NonMetalElement(15, "Phosphorus", "P", 31, "Pnictogens", 30.974, 15, 3, "Solid" , 221.0, 4));
        table.AddElement(new NonMetalElement(16, "Sulfur", "S", 32, "Chalcogen", 32.06, 16, 3, "Solid" , 204.0, 8));
        table.AddElement(new NonMetalElement(17, "Chlorine", "Cl", 35, "Halogen", 35.45, 17, 3, "Gas" , 199.0, 2));
        table.AddElement(new NonMetalElement(18, "Argon", "Ar", 40, "Noble Gas", 39.948, 18, 3, "Gas", 0.0, 1));

        // Period 4
        table.AddElement(new MetalElement(19, "Potassium", "K", 39, "Alkali Metal", 39.098, 1, 4, "Solid"));
        table.AddElement(new MetalElement(20, "Calcium", "Ca", 40, "Alkaline Earth Metal", 40.078, 2, 4, "Solid"));
        table.AddElement(new MetalElement(21, "Scandium", "Sc", 45, "Transition Metal", 44.956, 3, 4, "Solid"));
        table.AddElement(new MetalElement(22, "Titanium", "Ti", 48, "Transition Metal", 47.867, 4, 4, "Solid"));
        table.AddElement(new MetalElement(23, "Vanadium", "V", 51, "Transition Metal", 50.942, 5, 4, "Solid"));
        table.AddElement(new MetalElement(24, "Chromium", "Cr", 52, "Transition Metal", 51.996, 6, 4, "Solid"));
        table.AddElement(new MetalElement(25, "Manganese", "Mn", 55, "Transition Metal", 54.938, 7, 4, "Solid"));
        table.AddElement(new MetalElement(26, "Iron", "Fe", 56, "Transition Metal", 55.845, 8, 4, "Solid"));
        table.AddElement(new MetalElement(27, "Cobalt", "Co", 59, "Transition Metal", 58.933, 9, 4, "Solid"));
        table.AddElement(new MetalElement(28, "Nickel", "Ni", 59, "Transition Metal", 58.693, 10, 4, "Solid"));
        table.AddElement(new MetalElement(29, "Copper", "Cu", 64, "Transition Metal", 63.546, 11, 4, "Solid"));
        table.AddElement(new MetalElement(30, "Zinc", "Zn", 65, "Transition Metal", 65.38, 12, 4, "Solid"));
        table.AddElement(new MetalElement(31, "Gallium", "Ga", 70, "Post-Transition Metal", 69.723, 13, 4, "Solid"));
        table.AddElement(new MetalloidElement(32, "Germanium", "Ge", 73, "Carbon Group", 72.630, 14, 4, "Solid"));
        table.AddElement(new MetalloidElement(33, "Arsenic", "As", 75, "Pnictogens", 74.922, 15, 4, "Solid"));
        table.AddElement(new NonMetalElement(34, "Selenium", "Se", 79, "Chalcogen", 78.971, 16, 4, "Solid", 232.0, 8));
        table.AddElement(new NonMetalElement(35, "Bromine", "Br", 80, "Halogen", 79.904, 17, 4, "Liquid", 228.0, 2));
        table.AddElement(new NonMetalElement(36, "Krypton", "Kr", 84, "Noble Gas", 83.798, 18, 4, "Gas", 0.0, 1));

        // Period 5
        table.AddElement(new MetalElement(37, "Rubidium", "Rb", 85, "Alkali Metal", 85.468, 1, 5, "Solid"));
        table.AddElement(new MetalElement(38, "Strontium", "Sr", 88, "Alkaline Earth Metal", 87.62, 2, 5, "Solid"));
        table.AddElement(new MetalElement(39, "Yttrium", "Y", 89, "Transition Metal", 88.906, 3, 5, "Solid"));
        table.AddElement(new MetalElement(40, "Zirconium", "Zr", 91, "Transition Metal", 91.224, 4, 5, "Solid"));
        table.AddElement(new MetalElement(41, "Niobium", "Nb", 93, "Transition Metal", 92.906, 5, 5, "Solid"));
        table.AddElement(new MetalElement(42, "Molybdenum", "Mo", 96, "Transition Metal", 95.95, 6, 5, "Solid"));
        table.AddElement(new MetalElement(43, "Technetium", "Tc", 98, "Transition Metal", 98.0, 7, 5, "Solid"));
        table.AddElement(new MetalElement(44, "Ruthenium", "Ru", 101, "Transition Metal", 101.07, 8, 5, "Solid"));
        table.AddElement(new MetalElement(45, "Rhodium", "Rh", 103, "Transition Metal", 102.91, 9, 5, "Solid"));
        table.AddElement(new MetalElement(46, "Palladium", "Pd", 106, "Transition Metal", 106.42, 10, 5, "Solid"));
        table.AddElement(new MetalElement(47, "Silver", "Ag", 108, "Transition Metal", 107.87, 11, 5, "Solid"));
        table.AddElement(new MetalElement(48, "Cadmium", "Cd", 112, "Transition Metal", 112.41, 12, 5, "Solid"));
        table.AddElement(new MetalElement(49, "Indium", "In", 115, "Post-Transition Metal", 114.82, 13, 5, "Solid"));
        table.AddElement(new MetalElement(50, "Tin", "Sn", 119, "Post-Transition Metal", 118.71, 14, 5, "Solid"));
        table.AddElement(new MetalloidElement(51, "Antimony", "Sb", 122, "Pnictogens", 121.76, 15, 5, "Solid"));
        table.AddElement(new MetalloidElement(52, "Tellurium", "Te", 128, "Chalcogen", 127.60, 16, 5, "Solid"));
        table.AddElement(new NonMetalElement(53, "Iodine", "I", 127, "Halogen", 126.90, 17, 5, "Solid", 266.0, 2));
        table.AddElement(new NonMetalElement(54, "Xenon", "Xe", 131, "Noble Gas", 131.29, 18, 5, "Gas", 0.0, 1));

        // Period 6 (Pre Lanthanides)
        table.AddElement(new MetalElement(55, "Cesium", "Cs", 133, "Alkali Metal", 132.91, 1, 6, "Solid"));
        table.AddElement(new MetalElement(56, "Barium", "Ba", 137, "Alkaline Earth Metal", 137.33, 2, 6, "Solid"));

        // Period 6 (Lanthanides)
        table.AddElement(new MetalElement(57, "Lanthanum", "La", 139, "Lanthanide", 138.91, 3, 6, "Solid"));
        table.AddElement(new MetalElement(58, "Cerium", "Ce", 140, "Lanthanide", 140.12, 3, 6, "Solid"));
        table.AddElement(new MetalElement(59, "Praseodymium", "Pr", 141, "Lanthanide", 140.91, 3, 6, "Solid"));
        table.AddElement(new MetalElement(60, "Neodymium", "Nd", 144, "Lanthanide", 144.24, 3, 6, "Solid"));
        table.AddElement(new MetalElement(61, "Promethium", "Pm", 145, "Lanthanide", 145.00, 3, 6, "Solid"));
        table.AddElement(new MetalElement(62, "Samarium", "Sm", 150, "Lanthanide", 150.36, 3, 6, "Solid"));
        table.AddElement(new MetalElement(63, "Europium", "Eu", 152, "Lanthanide", 151.96, 3, 6, "Solid"));
        table.AddElement(new MetalElement(64, "Gadolinium", "Gd", 157, "Lanthanide", 157.25, 3, 6, "Solid"));
        table.AddElement(new MetalElement(65, "Terbium", "Tb", 159, "Lanthanide", 158.93, 3, 6, "Solid"));
        table.AddElement(new MetalElement(66, "Dysprosium", "Dy", 162, "Lanthanide", 162.50, 3, 6, "Solid"));
        table.AddElement(new MetalElement(67, "Holmium", "Ho", 165, "Lanthanide", 164.93, 3, 6, "Solid"));
        table.AddElement(new MetalElement(68, "Erbium", "Er", 167, "Lanthanide", 167.26, 3, 6, "Solid"));
        table.AddElement(new MetalElement(69, "Thulium", "Tm", 169, "Lanthanide", 168.93, 3, 6, "Solid"));
        table.AddElement(new MetalElement(70, "Ytterbium", "Yb", 173, "Lanthanide", 173.05, 3, 6, "Solid"));
        table.AddElement(new MetalElement(71, "Lutetium", "Lu", 175, "Lanthanide", 174.97, 3, 6, "Solid"));

        // Period 6 (Post Lanthanides)
        table.AddElement(new MetalElement(72, "Hafnium", "Hf", 178, "Transition Metal", 178.49, 4, 6, "Solid"));
        table.AddElement(new MetalElement(73, "Tantalum", "Ta", 181, "Transition Metal", 180.95, 5, 6, "Solid"));
        table.AddElement(new MetalElement(74, "Tungsten", "W", 184, "Transition Metal", 183.84, 6, 6, "Solid"));
        table.AddElement(new MetalElement(75, "Rhenium", "Re", 186, "Transition Metal", 186.21, 7, 6, "Solid"));
        table.AddElement(new MetalElement(76, "Osmium", "Os", 190, "Transition Metal", 190.23, 8, 6, "Solid"));
        table.AddElement(new MetalElement(77, "Iridium", "Ir", 192, "Transition Metal", 192.22, 9, 6, "Solid"));
        table.AddElement(new MetalElement(78, "Platinum", "Pt", 195, "Transition Metal", 195.08, 10, 6, "Solid"));
        table.AddElement(new MetalElement(79, "Gold", "Au", 197, "Transition Metal", 196.97, 11, 6, "Solid"));
        table.AddElement(new MetalElement(80, "Mercury", "Hg", 201, "Transition Metal", 200.59, 12, 6, "Liquid"));
        table.AddElement(new MetalElement(81, "Thallium", "Tl", 204, "Post-Transition Metal", 204.38, 13, 6, "Solid"));
        table.AddElement(new MetalElement(82, "Lead", "Pb", 207, "Post-Transition Metal", 207.20, 14, 6, "Solid"));
        table.AddElement(new MetalElement(83, "Bismuth", "Bi", 209, "Post-Transition Metal", 208.98, 15, 6, "Solid"));
        table.AddElement(new MetalElement(84, "Polonium", "Po", 209, "Post-Transition Metal", 209.00, 16, 6, "Solid"));
        table.AddElement(new NonMetalElement(85, "Astatine", "At", 210, "Halogen", 210.00, 17, 6, "Solid", 0.0, 2));
        table.AddElement(new NonMetalElement(86, "Radon", "Rn", 222, "Noble Gas", 222.00, 18, 6, "Gas", 0.0, 1));

        // Period 7 (Pre Actinides)
        table.AddElement(new MetalElement(87, "Francium", "Fr", 223, "Alkali Metal", 223.00, 1, 7, "Solid"));
        table.AddElement(new MetalElement(88, "Radium", "Ra", 226, "Alkaline Earth Metal", 226.03, 2, 7, "Solid"));

        // Period 7 (Actinides)
        table.AddElement(new MetalElement(89, "Actinium", "Ac", 227, "Actinide", 227.03, 3, 7, "Solid"));
        table.AddElement(new MetalElement(90, "Thorium", "Th", 232, "Actinide", 232.04, 3, 7, "Solid"));
        table.AddElement(new MetalElement(91, "Protactinium", "Pa", 231, "Actinide", 231.04, 3, 7, "Solid"));
        table.AddElement(new MetalElement(92, "Uranium", "U", 238, "Actinide", 238.03, 3, 7, "Solid"));
        table.AddElement(new MetalElement(93, "Neptunium", "Np", 237, "Actinide", 237.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(94, "Plutonium", "Pu", 244, "Actinide", 244.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(95, "Americium", "Am", 243, "Actinide", 243.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(96, "Curium", "Cm", 247, "Actinide", 247.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(97, "Berkelium", "Bk", 247, "Actinide", 247.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(98, "Californium", "Cf", 251, "Actinide", 251.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(99, "Einsteinium", "Es", 252, "Actinide", 252.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(100, "Fermium", "Fm", 257, "Actinide", 257.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(101, "Mendelevium", "Md", 258, "Actinide", 258.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(102, "Nobelium", "No", 259, "Actinide", 259.00, 3, 7, "Solid"));
        table.AddElement(new MetalElement(103, "Lawrencium", "Lr", 262, "Actinide", 262.00, 3, 7, "Solid"));

        // Period 7 (Post-Actinides)
        table.AddElement(new MetalElement(104, "Rutherfordium", "Rf", 267, "Transition Metal", 267.00, 4, 7, "Solid"));
        table.AddElement(new MetalElement(105, "Dubnium", "Db", 270, "Transition Metal", 270.00, 5, 7, "Solid"));
        table.AddElement(new MetalElement(106, "Seaborgium", "Sg", 271, "Transition Metal", 271.00, 6, 7, "Solid"));
        table.AddElement(new MetalElement(107, "Bohrium", "Bh", 270, "Transition Metal", 270.00, 7, 7, "Solid"));
        table.AddElement(new MetalElement(108, "Hassium", "Hs", 277, "Transition Metal", 277.00, 8, 7, "Solid"));
        table.AddElement(new MetalElement(109, "Meitnerium", "Mt", 278, "Transition Metal", 278.00, 9, 7, "Solid"));
        table.AddElement(new MetalElement(110, "Darmstadtium", "Ds", 281, "Transition Metal", 281.00, 10, 7, "Solid"));
        table.AddElement(new MetalElement(111, "Roentgenium", "Rg", 282, "Transition Metal", 282.00, 11, 7, "Solid"));
        table.AddElement(new MetalElement(112, "Copernicium", "Cn", 285, "Transition Metal", 285.00, 12, 7, "Liquid"));
        table.AddElement(new MetalElement(113, "Nihonium", "Nh", 286, "Post-Transition Metal", 286.00, 13, 7, "Solid"));
        table.AddElement(new MetalElement(114, "Flerovium", "Fl", 289, "Post-Transition Metal", 289.00, 14, 7, "Solid"));
        table.AddElement(new MetalElement(115, "Moscovium", "Mc", 290, "Post-Transition Metal", 290.00, 15, 7, "Solid"));
        table.AddElement(new MetalElement(116, "Livermorium", "Lv", 293, "Post-Transition Metal", 293.00, 16, 7, "Solid"));
        table.AddElement(new NonMetalElement(117, "Tennessine", "Ts", 294, "Halogen", 294.00, 17, 7, "Solid", 0.0, 2));
        table.AddElement(new NonMetalElement(118, "Oganesson", "Og", 294, "Noble Gas", 294.00, 18, 7, "Gas", 0.0, 1));

        IsotopeData.AddIsotopes(table);
        ElectronData.AddElectronConfigurations(table);
        PhysicalPropertyData.AddPhysicalPropertyData(table);
        ElectricalPropertyData.AddElectricalPropertyData(table);
        return table;

    }
}

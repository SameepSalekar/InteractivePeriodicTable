public static class IsotopeData
{
    public static void AddIsotopes(PeriodicTable table)
    {
        AddHydrogenIsotopes(table);
        AddHeliumIsotopes(table);
        AddLithiumIsotopes(table);
        AddBerylliumIsotopes(table);
        AddBoronIsotopes(table);
        AddCarbonIsotopes(table);
        AddNitrogenIsotopes(table);
        AddOxygenIsotopes(table);
        AddFluorineIsotopes(table);
        AddNeonIsotopes(table);
        AddSodiumIsotopes(table);
        AddMagnesiumIsotopes(table);
        AddAluminumIsotopes(table);
        AddSiliconIsotopes(table);
        AddPhosphorusIsotopes(table);
        AddSulfurIsotopes(table);
        AddChlorineIsotopes(table);
        AddArgonIsotopes(table);
        AddPotassiumIsotopes(table);
        AddCalciumIsotopes(table);
        AddScandiumIsotopes(table);
        AddTitaniumIsotopes(table);
        AddVanadiumIsotopes(table);
        AddChromiumIsotopes(table);
        AddManganeseIsotopes(table);
        AddIronIsotopes(table);
        AddCobaltIsotopes(table);
        AddNickelIsotopes(table);
        AddCopperIsotopes(table);
        AddZincIsotopes(table);
        AddGalliumIsotopes(table);
        AddGermaniumIsotopes(table);
        AddArsenicIsotopes(table);
        AddSeleniumIsotopes(table);
        AddBromineIsotopes(table);
        AddKryptonIsotopes(table);

        AddRubidiumIsotopes(table);
        AddStrontiumIsotopes(table);
        AddYttriumIsotopes(table);
        AddZirconiumIsotopes(table);
        AddNiobiumIsotopes(table);
        AddMolybdenumIsotopes(table);
        AddTechnetiumIsotopes(table);
        AddRutheniumIsotopes(table);
        AddRhodiumIsotopes(table);
        AddPalladiumIsotopes(table);
        AddSilverIsotopes(table);
        AddCadmiumIsotopes(table);
        AddIndiumIsotopes(table);
        AddTinIsotopes(table);
        AddAntimonyIsotopes(table);
        AddTelluriumIsotopes(table);
        AddIodineIsotopes(table);
        AddXenonIsotopes(table);

        AddCesiumIsotopes(table);
        AddBariumIsotopes(table);
        AddLanthanumIsotopes(table);
        AddCeriumIsotopes(table);
        AddPraseodymiumIsotopes(table);
        AddNeodymiumIsotopes(table);
        AddPromethiumIsotopes(table);
        AddSamariumIsotopes(table);
        AddEuropiumIsotopes(table);
        AddGadoliniumIsotopes(table);
        AddTerbiumIsotopes(table);
        AddDysprosiumIsotopes(table);
        AddHolmiumIsotopes(table);
        AddErbiumIsotopes(table);
        AddThuliumIsotopes(table);
        AddYtterbiumIsotopes(table);
        AddLutetiumIsotopes(table);

        AddHafniumIsotopes(table);
        AddTantalumIsotopes(table);
        AddTungstenIsotopes(table);
        AddRheniumIsotopes(table);
        AddOsmiumIsotopes(table);
        AddIridiumIsotopes(table);
        AddPlatinumIsotopes(table);
        AddGoldIsotopes(table);
        AddMercuryIsotopes(table);
        AddThalliumIsotopes(table);
        AddLeadIsotopes(table);
        AddBismuthIsotopes(table);
        AddPoloniumIsotopes(table);
        AddAstatineIsotopes(table);
        AddRadonIsotopes(table);

        AddFranciumIsotopes(table);
        AddRadiumIsotopes(table);
        AddActiniumIsotopes(table);
        AddThoriumIsotopes(table);
        AddProtactiniumIsotopes(table);
        AddUraniumIsotopes(table);
        AddNeptuniumIsotopes(table);
        AddPlutoniumIsotopes(table);
        AddAmericiumIsotopes(table);
        AddCuriumIsotopes(table);
        AddBerkeliumIsotopes(table);
        AddCaliforniumIsotopes(table);
        AddEinsteiniumIsotopes(table);
        AddFermiumIsotopes(table);
        AddMendeleviumIsotopes(table);
        AddNobeliumIsotopes(table);
        AddLawrenciumIsotopes(table);

        AddRutherfordiumIsotopes(table);
        AddDubniumIsotopes(table);
        AddSeaborgiumIsotopes(table);
        AddBohriumIsotopes(table);
        AddHassiumIsotopes(table);
        AddMeitneriumIsotopes(table);
        AddDarmstadtiumIsotopes(table);
        AddRoentgeniumIsotopes(table);
        AddCoperniciumIsotopes(table);
        AddNihoniumIsotopes(table);
        AddFleroviumIsotopes(table);
        AddMoscoviumIsotopes(table);
        AddLivermoriumIsotopes(table);
        AddTennessineIsotopes(table);
        AddOganessonIsotopes(table);
    }

    private static void AddHydrogenIsotopes(PeriodicTable table)
    {
        Element element = table.Search("H");

        element.AddIsotope(new Isotope("Hydrogen-1", 1, 0, 1.00782503223, 1.00782503223, 99.9885, "Stable"));
        element.AddIsotope(new Isotope("Hydrogen-2", 2, 1, 2.01410177812, 2.01410177812, 0.0115, "Stable"));
        element.AddIsotope(new Isotope("Hydrogen-3", 3, 2, 3.0160492779, 3.0160492779, 0.0, "Unstable"));
    }

        private static void AddHeliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("He");

        element.AddIsotope(new Isotope("Helium-3", 3, 1, 3.0160293201, 3.0160293201, 0.000134, "Stable"));
        element.AddIsotope(new Isotope("Helium-4", 4, 2, 4.00260325413, 4.00260325413, 99.999866, "Stable"));
    }

        private static void AddLithiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Li");

        element.AddIsotope(new Isotope("Lithium-6", 6, 3, 6.0151228874, 6.0151228874, 7.59, "Stable"));
        element.AddIsotope(new Isotope("Lithium-7", 7, 4, 7.0160034366, 7.0160034366, 92.41, "Stable"));
    }

    private static void AddBerylliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Be");

        element.AddIsotope(new Isotope("Beryllium-9", 9, 5, 9.0121822, 9.0121822, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Beryllium-10", 10, 6, 10.0135338, 10.0135338, 0.0, "Unstable"));
    }

    private static void AddBoronIsotopes(PeriodicTable table)
    {
        Element element = table.Search("B");

        element.AddIsotope(new Isotope("Boron-10", 10, 5, 10.01293695, 10.01293695, 19.9, "Stable"));
        element.AddIsotope(new Isotope("Boron-11", 11, 6, 11.00930536, 11.00930536, 80.1, "Stable"));
    }

    private static void AddCarbonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("C");

        element.AddIsotope(new Isotope("Carbon-12", 12, 6, 12.0000000, 12.0000000, 98.93, "Stable"));
        element.AddIsotope(new Isotope("Carbon-13", 13, 7, 13.00335483507, 13.00335483507, 1.07, "Stable"));
        element.AddIsotope(new Isotope("Carbon-14", 14, 8, 14.0032419884, 14.0032419884, 0.0, "Unstable"));
    }

    private static void AddNitrogenIsotopes(PeriodicTable table)
    {
        Element element = table.Search("N");

        element.AddIsotope(new Isotope("Nitrogen-14", 14, 7, 14.00307400443, 14.00307400443, 99.632, "Stable"));
        element.AddIsotope(new Isotope("Nitrogen-15", 15, 8, 15.00010889888, 15.00010889888, 0.368, "Stable"));
    }

    private static void AddOxygenIsotopes(PeriodicTable table)
    {
        Element element = table.Search("O");

        element.AddIsotope(new Isotope("Oxygen-16", 16, 8, 15.99491461957, 15.99491461957, 99.757, "Stable"));
        element.AddIsotope(new Isotope("Oxygen-17", 17, 9, 16.99913175650, 16.99913175650, 0.038, "Stable"));
        element.AddIsotope(new Isotope("Oxygen-18", 18, 10, 17.99915961286, 17.99915961286, 0.205, "Stable"));
    }

    private static void AddFluorineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("F");

        element.AddIsotope(new Isotope("Fluorine-18", 18, 9, 18.0009373, 18.0009373, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Fluorine-19", 19, 10, 18.99840316273, 18.99840316273, 100.0, "Stable"));
    }


    private static void AddNeonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ne");

        element.AddIsotope(new Isotope("Neon-20", 20, 10, 19.9924401762, 19.9924401762, 90.48, "Stable"));
        element.AddIsotope(new Isotope("Neon-21", 21, 11, 20.993846685, 20.993846685, 0.27, "Stable"));
        element.AddIsotope(new Isotope("Neon-22", 22, 12, 21.991385114, 21.991385114, 9.25, "Stable"));
    }

    private static void AddSodiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Na");

        element.AddIsotope(new Isotope("Sodium-22", 22, 11, 21.9944374, 21.9944374, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Sodium-23", 23, 12, 22.9897692820, 22.9897692820, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Sodium-24", 24, 13, 23.99096295, 23.99096295, 0.0, "Unstable"));
    }

    private static void AddMagnesiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Mg");

        element.AddIsotope(new Isotope("Magnesium-24", 24, 12, 23.985041697, 23.985041697, 78.99, "Stable"));
        element.AddIsotope(new Isotope("Magnesium-25", 25, 13, 24.985836976, 24.985836976, 10.00, "Stable"));
        element.AddIsotope(new Isotope("Magnesium-26", 26, 14, 25.982592968, 25.982592968, 11.01, "Stable"));
    }

    private static void AddAluminumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Al");

        element.AddIsotope(new Isotope("Aluminum-26", 26, 13, 25.986891904, 25.986891904, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Aluminum-27", 27, 14, 26.98153853, 26.98153853, 100.0, "Stable"));
    }

    private static void AddSiliconIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Si");

        element.AddIsotope(new Isotope("Silicon-28", 28, 14, 27.97692653465, 27.97692653465, 92.223, "Stable"));
        element.AddIsotope(new Isotope("Silicon-29", 29, 15, 28.97649466490, 28.97649466490, 4.685, "Stable"));
        element.AddIsotope(new Isotope("Silicon-30", 30, 16, 29.973770136, 29.973770136, 3.092, "Stable"));
        element.AddIsotope(new Isotope("Silicon-32", 32, 18, 31.97415154, 31.97415154, 0.0, "Unstable"));
    }


    private static void AddPhosphorusIsotopes(PeriodicTable table)
    {
        Element element = table.Search("P");

        element.AddIsotope(new Isotope("Phosphorus-31", 31, 16, 30.97376199842, 30.97376199842, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Phosphorus-32", 32, 17, 31.973907643, 31.973907643, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Phosphorus-33", 33, 18, 32.9717257, 32.9717257, 0.0, "Unstable"));
    }


    private static void AddSulfurIsotopes(PeriodicTable table)
    {
        Element element = table.Search("S");

        element.AddIsotope(new Isotope("Sulfur-32", 32, 16, 31.9720711744, 31.9720711744, 94.99, "Stable"));
        element.AddIsotope(new Isotope("Sulfur-33", 33, 17, 32.9714589098, 32.9714589098, 0.75, "Stable"));
        element.AddIsotope(new Isotope("Sulfur-34", 34, 18, 33.967867004, 33.967867004, 4.25, "Stable"));
        element.AddIsotope(new Isotope("Sulfur-35", 35, 19, 34.96903231, 34.96903231, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Sulfur-36", 36, 20, 35.96708071, 35.96708071, 0.01, "Stable"));
    }

    private static void AddChlorineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cl");

        element.AddIsotope(new Isotope("Chlorine-35", 35, 18, 34.968852682, 34.968852682, 75.78, "Stable"));
        element.AddIsotope(new Isotope("Chlorine-36", 36, 19, 35.968306809, 35.968306809, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Chlorine-37", 37, 20, 36.965902602, 36.965902602, 24.22, "Stable"));
    }

    private static void AddArgonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ar");

        element.AddIsotope(new Isotope("Argon-36", 36, 18, 35.967545105, 35.967545105, 0.3336, "Stable"));
        element.AddIsotope(new Isotope("Argon-38", 38, 20, 37.96273211, 37.96273211, 0.0629, "Stable"));
        element.AddIsotope(new Isotope("Argon-39", 39, 21, 38.9643130, 38.9643130, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Argon-40", 40, 22, 39.9623831237, 39.9623831237, 99.6035, "Stable"));
        element.AddIsotope(new Isotope("Argon-42", 42, 24, 41.9630457, 41.9630457, 0.0, "Unstable"));
    }

    private static void AddPotassiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("K");

        element.AddIsotope(new Isotope("Potassium-39", 39, 20, 38.96370668, 38.96370668, 93.2581, "Stable"));
        element.AddIsotope(new Isotope("Potassium-40", 40, 21, 39.96399817, 39.96399817, 0.0117, "Unstable"));
        element.AddIsotope(new Isotope("Potassium-41", 41, 22, 40.96182526, 40.96182526, 6.7302, "Stable"));
    }

    private static void AddCalciumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ca");

        element.AddIsotope(new Isotope("Calcium-40", 40, 20, 39.96259098, 39.96259098, 96.941, "Stable"));
        element.AddIsotope(new Isotope("Calcium-42", 42, 22, 41.95861801, 41.95861801, 0.647, "Stable"));
        element.AddIsotope(new Isotope("Calcium-43", 43, 23, 42.9587666, 42.9587666, 0.135, "Stable"));
        element.AddIsotope(new Isotope("Calcium-44", 44, 24, 43.9554818, 43.9554818, 2.086, "Stable"));
        element.AddIsotope(new Isotope("Calcium-46", 46, 26, 45.9536890, 45.9536890, 0.004, "Stable"));
        element.AddIsotope(new Isotope("Calcium-48", 48, 28, 47.9525228, 47.9525228, 0.187, "Stable"));
    }


    private static void AddScandiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sc");

        element.AddIsotope(new Isotope("Scandium-45", 45, 24, 44.9559083, 44.9559083, 100.0, "Stable"));
    }

    private static void AddTitaniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ti");

        element.AddIsotope(new Isotope("Titanium-46", 46, 24, 45.9526277, 45.9526277, 8.25, "Stable"));
        element.AddIsotope(new Isotope("Titanium-47", 47, 25, 46.9517588, 46.9517588, 7.44, "Stable"));
        element.AddIsotope(new Isotope("Titanium-48", 48, 26, 47.94794198, 47.94794198, 73.72, "Stable"));
        element.AddIsotope(new Isotope("Titanium-49", 49, 27, 48.9478657, 48.9478657, 5.41, "Stable"));
        element.AddIsotope(new Isotope("Titanium-50", 50, 28, 49.9447869, 49.9447869, 5.18, "Stable"));
    }

    private static void AddVanadiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("V");

        element.AddIsotope(new Isotope("Vanadium-50", 50, 27, 49.9471560, 49.9471560, 0.250, "Unstable"));
        element.AddIsotope(new Isotope("Vanadium-51", 51, 28, 50.9439570, 50.9439570, 99.750, "Stable"));
    }

    private static void AddChromiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cr");

        element.AddIsotope(new Isotope("Chromium-50", 50, 26, 49.9460418, 49.9460418, 4.345, "Stable"));
        element.AddIsotope(new Isotope("Chromium-52", 52, 28, 51.9405062, 51.9405062, 83.789, "Stable"));
        element.AddIsotope(new Isotope("Chromium-53", 53, 29, 52.9406482, 52.9406482, 9.501, "Stable"));
        element.AddIsotope(new Isotope("Chromium-54", 54, 30, 53.9388792, 53.9388792, 2.365, "Stable"));
    }

    private static void AddManganeseIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Mn");

        element.AddIsotope(new Isotope("Manganese-55", 55, 30, 54.9380439, 54.9380439, 100.0, "Stable"));
    }

    private static void AddIronIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Fe");

        element.AddIsotope(new Isotope("Iron-54", 54, 28, 53.93960899, 53.93960899, 5.845, "Stable"));
        element.AddIsotope(new Isotope("Iron-56", 56, 30, 55.93493633, 55.93493633, 91.754, "Stable"));
        element.AddIsotope(new Isotope("Iron-57", 57, 31, 56.93539284, 56.93539284, 2.119, "Stable"));
        element.AddIsotope(new Isotope("Iron-58", 58, 32, 57.93327443, 57.93327443, 0.282, "Stable"));
    }

    private static void AddCobaltIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Co");

        element.AddIsotope(new Isotope("Cobalt-59", 59, 32, 58.9331943, 58.9331943, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Cobalt-60", 60, 33, 59.9338171, 59.9338171, 0.0, "Unstable"));
    }

    private static void AddNickelIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ni");

        element.AddIsotope(new Isotope("Nickel-58", 58, 30, 57.9353429, 57.9353429, 68.077, "Stable"));
        element.AddIsotope(new Isotope("Nickel-60", 60, 32, 59.9307864, 59.9307864, 26.223, "Stable"));
        element.AddIsotope(new Isotope("Nickel-61", 61, 33, 60.9310560, 60.9310560, 1.140, "Stable"));
        element.AddIsotope(new Isotope("Nickel-62", 62, 34, 61.9283451, 61.9283451, 3.635, "Stable"));
        element.AddIsotope(new Isotope("Nickel-64", 64, 36, 63.9279660, 63.9279660, 0.926, "Stable"));
    }

    private static void AddCopperIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cu");

        element.AddIsotope(new Isotope("Copper-63", 63, 34, 62.9295975, 62.9295975, 69.15, "Stable"));
        element.AddIsotope(new Isotope("Copper-65", 65, 36, 64.9277895, 64.9277895, 30.85, "Stable"));
    }

    private static void AddZincIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Zn");

        element.AddIsotope(new Isotope("Zinc-64", 64, 34, 63.9291422, 63.9291422, 48.63, "Stable"));
        element.AddIsotope(new Isotope("Zinc-66", 66, 36, 65.9260338, 65.9260338, 27.90, "Stable"));
        element.AddIsotope(new Isotope("Zinc-67", 67, 37, 66.9271277, 66.9271277, 4.10, "Stable"));
        element.AddIsotope(new Isotope("Zinc-68", 68, 38, 67.9248442, 67.9248442, 18.75, "Stable"));
        element.AddIsotope(new Isotope("Zinc-70", 70, 40, 69.9253193, 69.9253193, 0.62, "Stable"));
    }

    private static void AddGalliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ga");

        element.AddIsotope(new Isotope("Gallium-69", 69, 38, 68.9255735, 68.9255735, 60.108, "Stable"));
        element.AddIsotope(new Isotope("Gallium-71", 71, 40, 70.9247026, 70.9247026, 39.892, "Stable"));
    }

    private static void AddGermaniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ge");

        element.AddIsotope(new Isotope("Germanium-70", 70, 38, 69.9242488, 69.9242488, 20.57, "Stable"));
        element.AddIsotope(new Isotope("Germanium-72", 72, 40, 71.9220758, 71.9220758, 27.45, "Stable"));
        element.AddIsotope(new Isotope("Germanium-73", 73, 41, 72.9234589, 72.9234589, 7.75, "Stable"));
        element.AddIsotope(new Isotope("Germanium-74", 74, 42, 73.9211778, 73.9211778, 36.50, "Stable"));
        element.AddIsotope(new Isotope("Germanium-76", 76, 44, 75.9214027, 75.9214027, 7.73, "Stable"));
    }

    private static void AddArsenicIsotopes(PeriodicTable table)
    {
        Element element = table.Search("As");

        element.AddIsotope(new Isotope("Arsenic-75", 75, 42, 74.9215946, 74.9215946, 100.0, "Stable"));
    }

    private static void AddSeleniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Se");

        element.AddIsotope(new Isotope("Selenium-74", 74, 40, 73.9224759, 73.9224759, 0.89, "Stable"));
        element.AddIsotope(new Isotope("Selenium-76", 76, 42, 75.9192137, 75.9192137, 9.37, "Stable"));
        element.AddIsotope(new Isotope("Selenium-77", 77, 43, 76.9199142, 76.9199142, 7.63, "Stable"));
        element.AddIsotope(new Isotope("Selenium-78", 78, 44, 77.9173093, 77.9173093, 23.77, "Stable"));
        element.AddIsotope(new Isotope("Selenium-80", 80, 46, 79.9165218, 79.9165218, 49.61, "Stable"));
        element.AddIsotope(new Isotope("Selenium-82", 82, 48, 81.9166995, 81.9166995, 8.73, "Stable"));
    }

    private static void AddBromineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Br");

        element.AddIsotope(new Isotope("Bromine-79", 79, 44, 78.9183376, 78.9183376, 50.69, "Stable"));
        element.AddIsotope(new Isotope("Bromine-81", 81, 46, 80.9162910, 80.9162910, 49.31, "Stable"));
    }

    private static void AddKryptonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Kr");

        element.AddIsotope(new Isotope("Krypton-78", 78, 42, 77.9203649, 77.9203649, 0.355, "Stable"));
        element.AddIsotope(new Isotope("Krypton-80", 80, 44, 79.9163781, 79.9163781, 2.286, "Stable"));
        element.AddIsotope(new Isotope("Krypton-82", 82, 46, 81.9134827, 81.9134827, 11.593, "Stable"));
        element.AddIsotope(new Isotope("Krypton-83", 83, 47, 82.9141272, 82.9141272, 11.500, "Stable"));
        element.AddIsotope(new Isotope("Krypton-84", 84, 48, 83.9114977, 83.9114977, 56.987, "Stable"));
        element.AddIsotope(new Isotope("Krypton-86", 86, 50, 85.9106106, 85.9106106, 17.279, "Stable"));
    }
    private static void AddRubidiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Rb");

        element.AddIsotope(new Isotope("Rubidium-85", 85, 48, 84.9117897, 84.9117897, 72.17, "Stable"));
        element.AddIsotope(new Isotope("Rubidium-87", 87, 50, 86.9091805, 86.9091805, 27.83, "Unstable"));
    }

    private static void AddStrontiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sr");

        element.AddIsotope(new Isotope("Strontium-84", 84, 46, 83.9134191, 83.9134191, 0.56, "Stable"));
        element.AddIsotope(new Isotope("Strontium-86", 86, 48, 85.9092607, 85.9092607, 9.86, "Stable"));
        element.AddIsotope(new Isotope("Strontium-87", 87, 49, 86.9088775, 86.9088775, 7.00, "Stable"));
        element.AddIsotope(new Isotope("Strontium-88", 88, 50, 87.9056125, 87.9056125, 82.58, "Stable"));
    }

    private static void AddYttriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Y");

        element.AddIsotope(new Isotope("Yttrium-89", 89, 50, 88.9058403, 88.9058403, 100.0, "Stable"));
    }

    private static void AddZirconiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Zr");

        element.AddIsotope(new Isotope("Zirconium-90", 90, 50, 89.9046977, 89.9046977, 51.45, "Stable"));
        element.AddIsotope(new Isotope("Zirconium-91", 91, 51, 90.9056396, 90.9056396, 11.22, "Stable"));
        element.AddIsotope(new Isotope("Zirconium-92", 92, 52, 91.9050347, 91.9050347, 17.15, "Stable"));
        element.AddIsotope(new Isotope("Zirconium-94", 94, 54, 93.9063108, 93.9063108, 17.38, "Stable"));
        element.AddIsotope(new Isotope("Zirconium-96", 96, 56, 95.9082714, 95.9082714, 2.80, "Stable"));
    }

    private static void AddNiobiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Nb");

        element.AddIsotope(new Isotope("Niobium-93", 93, 52, 92.9063730, 92.9063730, 100.0, "Stable"));
    }

    private static void AddMolybdenumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Mo");

        element.AddIsotope(new Isotope("Molybdenum-92", 92, 50, 91.9068079, 91.9068079, 14.84, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-94", 94, 52, 93.9050849, 93.9050849, 9.25, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-95", 95, 53, 94.9058388, 94.9058388, 15.92, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-96", 96, 54, 95.9046761, 95.9046761, 16.68, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-97", 97, 55, 96.9060181, 96.9060181, 9.55, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-98", 98, 56, 97.9054048, 97.9054048, 24.13, "Stable"));
        element.AddIsotope(new Isotope("Molybdenum-100", 100, 58, 99.9074718, 99.9074718, 9.63, "Stable"));
    }

    private static void AddTechnetiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Tc");

        element.AddIsotope(new Isotope("Technetium-98", 98, 55, 97.9072124, 97.9072124, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Technetium-99", 99, 56, 98.9062508, 98.9062508, 0.0, "Unstable"));
    }

    private static void AddRutheniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ru");

        element.AddIsotope(new Isotope("Ruthenium-96", 96, 52, 95.9075903, 95.9075903, 5.54, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-98", 98, 54, 97.9052868, 97.9052868, 1.87, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-99", 99, 55, 98.9059341, 98.9059341, 12.76, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-100", 100, 56, 99.9042143, 99.9042143, 12.60, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-101", 101, 57, 100.9055769, 100.9055769, 17.06, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-102", 102, 58, 101.9043441, 101.9043441, 31.55, "Stable"));
        element.AddIsotope(new Isotope("Ruthenium-104", 104, 60, 103.9054275, 103.9054275, 18.62, "Stable"));
    }
    private static void AddRhodiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Rh");

        element.AddIsotope(new Isotope("Rhodium-103", 103, 58, 102.9054980, 102.9054980, 100.0, "Stable"));
    }

    private static void AddPalladiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pd");

        element.AddIsotope(new Isotope("Palladium-102", 102, 56, 101.9056022, 101.9056022, 1.02, "Stable"));
        element.AddIsotope(new Isotope("Palladium-104", 104, 58, 103.9040305, 103.9040305, 11.14, "Stable"));
        element.AddIsotope(new Isotope("Palladium-105", 105, 59, 104.9050796, 104.9050796, 22.33, "Stable"));
        element.AddIsotope(new Isotope("Palladium-106", 106, 60, 105.9034804, 105.9034804, 27.33, "Stable"));
        element.AddIsotope(new Isotope("Palladium-108", 108, 62, 107.9038916, 107.9038916, 26.46, "Stable"));
        element.AddIsotope(new Isotope("Palladium-110", 110, 64, 109.9051722, 109.9051722, 11.72, "Stable"));
    }


    private static void AddSilverIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ag");

        element.AddIsotope(new Isotope("Silver-107", 107, 60, 106.9050916, 106.9050916, 51.839, "Stable"));
        element.AddIsotope(new Isotope("Silver-109", 109, 62, 108.9047553, 108.9047553, 48.161, "Stable"));
    }

    private static void AddCadmiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cd");

        element.AddIsotope(new Isotope("Cadmium-106", 106, 58, 105.9064599, 105.9064599, 1.25, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-108", 108, 60, 107.9041834, 107.9041834, 0.89, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-110", 110, 62, 109.9030066, 109.9030066, 12.49, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-111", 111, 63, 110.9041829, 110.9041829, 12.80, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-112", 112, 64, 111.9027629, 111.9027629, 24.13, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-113", 113, 65, 112.9044081, 112.9044081, 12.22, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-114", 114, 66, 113.9033651, 113.9033651, 28.73, "Stable"));
        element.AddIsotope(new Isotope("Cadmium-116", 116, 68, 115.9047632, 115.9047632, 7.49, "Stable"));
    }

    private static void AddIndiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("In");

        element.AddIsotope(new Isotope("Indium-113", 113, 64, 112.9040618, 112.9040618, 4.29, "Stable"));
        element.AddIsotope(new Isotope("Indium-115", 115, 66, 114.9038788, 114.9038788, 95.71, "Unstable"));
    }

    private static void AddTinIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sn");

        element.AddIsotope(new Isotope("Tin-112", 112, 62, 111.9048239, 111.9048239, 0.97, "Stable"));
        element.AddIsotope(new Isotope("Tin-114", 114, 64, 113.9027827, 113.9027827, 0.66, "Stable"));
        element.AddIsotope(new Isotope("Tin-115", 115, 65, 114.9033447, 114.9033447, 0.34, "Stable"));
        element.AddIsotope(new Isotope("Tin-116", 116, 66, 115.9017428, 115.9017428, 14.54, "Stable"));
        element.AddIsotope(new Isotope("Tin-117", 117, 67, 116.9029540, 116.9029540, 7.68, "Stable"));
        element.AddIsotope(new Isotope("Tin-118", 118, 68, 117.9016066, 117.9016066, 24.22, "Stable"));
        element.AddIsotope(new Isotope("Tin-119", 119, 69, 118.9033112, 118.9033112, 8.59, "Stable"));
        element.AddIsotope(new Isotope("Tin-120", 120, 70, 119.9022016, 119.9022016, 32.58, "Stable"));
        element.AddIsotope(new Isotope("Tin-122", 122, 72, 121.9034438, 121.9034438, 4.63, "Stable"));
        element.AddIsotope(new Isotope("Tin-124", 124, 74, 123.9052766, 123.9052766, 5.79, "Stable"));
    }

    private static void AddAntimonyIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sb");

        element.AddIsotope(new Isotope("Antimony-121", 121, 70, 120.9038120, 120.9038120, 57.21, "Stable"));
        element.AddIsotope(new Isotope("Antimony-123", 123, 72, 122.9042132, 122.9042132, 42.79, "Stable"));
    }

    private static void AddTelluriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Te");

        element.AddIsotope(new Isotope("Tellurium-120", 120, 68, 119.9040593, 119.9040593, 0.09, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-122", 122, 70, 121.9030435, 121.9030435, 2.55, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-123", 123, 71, 122.9042698, 122.9042698, 0.89, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-124", 124, 72, 123.9028171, 123.9028171, 4.74, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-125", 125, 73, 124.9044299, 124.9044299, 7.07, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-126", 126, 74, 125.9033109, 125.9033109, 18.84, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-128", 128, 76, 127.9044613, 127.9044613, 31.74, "Stable"));
        element.AddIsotope(new Isotope("Tellurium-130", 130, 78, 129.9062227, 129.9062227, 34.08, "Stable"));
    }

    private static void AddIodineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("I");

        element.AddIsotope(new Isotope("Iodine-127", 127, 74, 126.9044719, 126.9044719, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Iodine-129", 129, 76, 128.9049846, 128.9049846, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Iodine-131", 131, 78, 130.9061246, 130.9061246, 0.0, "Unstable"));
    }

    private static void AddXenonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Xe");

        element.AddIsotope(new Isotope("Xenon-124", 124, 70, 123.9058920, 123.9058920, 0.095, "Stable"));
        element.AddIsotope(new Isotope("Xenon-126", 126, 72, 125.9042983, 125.9042983, 0.089, "Stable"));
        element.AddIsotope(new Isotope("Xenon-128", 128, 74, 127.9035310, 127.9035310, 1.910, "Stable"));
        element.AddIsotope(new Isotope("Xenon-129", 129, 75, 128.9047809, 128.9047809, 26.401, "Stable"));
        element.AddIsotope(new Isotope("Xenon-130", 130, 76, 129.9035093, 129.9035093, 4.071, "Stable"));
        element.AddIsotope(new Isotope("Xenon-131", 131, 77, 130.9050841, 130.9050841, 21.232, "Stable"));
        element.AddIsotope(new Isotope("Xenon-132", 132, 78, 131.9041551, 131.9041551, 26.909, "Stable"));
        element.AddIsotope(new Isotope("Xenon-134", 134, 80, 133.9053947, 133.9053947, 10.436, "Stable"));
        element.AddIsotope(new Isotope("Xenon-136", 136, 82, 135.9072145, 135.9072145, 8.857, "Stable"));
    }

    private static void AddCesiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cs");

        element.AddIsotope(new Isotope("Cesium-133", 133, 78, 132.90545196, 132.90545196, 100.0, "Stable"));
        element.AddIsotope(new Isotope("Cesium-137", 137, 82, 136.90708923, 136.90708923, 0.0, "Unstable"));
    }

    private static void AddBariumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ba");

        element.AddIsotope(new Isotope("Barium-130", 130, 74, 129.9063207, 129.9063207, 0.106, "Stable"));
        element.AddIsotope(new Isotope("Barium-132", 132, 76, 131.9050611, 131.9050611, 0.101, "Stable"));
        element.AddIsotope(new Isotope("Barium-134", 134, 78, 133.9045082, 133.9045082, 2.417, "Stable"));
        element.AddIsotope(new Isotope("Barium-135", 135, 79, 134.9056884, 134.9056884, 6.592, "Stable"));
        element.AddIsotope(new Isotope("Barium-136", 136, 80, 135.9045759, 135.9045759, 7.854, "Stable"));
        element.AddIsotope(new Isotope("Barium-137", 137, 81, 136.9058271, 136.9058271, 11.232, "Stable"));
        element.AddIsotope(new Isotope("Barium-138", 138, 82, 137.9052470, 137.9052470, 71.698, "Stable"));
    }

    private static void AddLanthanumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("La");

        element.AddIsotope(new Isotope("Lanthanum-138", 138, 81, 137.9071149, 137.9071149, 0.0902, "Unstable"));
        element.AddIsotope(new Isotope("Lanthanum-139", 139, 82, 138.9063563, 138.9063563, 99.9098, "Stable"));
    }

    private static void AddCeriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ce");

        element.AddIsotope(new Isotope("Cerium-136", 136, 78, 135.9071292, 135.9071292, 0.185, "Stable"));
        element.AddIsotope(new Isotope("Cerium-138", 138, 80, 137.9059910, 137.9059910, 0.251, "Stable"));
        element.AddIsotope(new Isotope("Cerium-140", 140, 82, 139.9054431, 139.9054431, 88.450, "Stable"));
        element.AddIsotope(new Isotope("Cerium-142", 142, 84, 141.9092504, 141.9092504, 11.114, "Stable"));
    }

    private static void AddPraseodymiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pr");

        element.AddIsotope(new Isotope("Praseodymium-141", 141, 82, 140.9076576, 140.9076576, 100.0, "Stable"));
    }

    private static void AddNeodymiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Nd");

        element.AddIsotope(new Isotope("Neodymium-142", 142, 82, 141.9077290, 141.9077290, 27.152, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-143", 143, 83, 142.9098200, 142.9098200, 12.174, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-144", 144, 84, 143.9100930, 143.9100930, 23.798, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-145", 145, 85, 144.9125793, 144.9125793, 8.293, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-146", 146, 86, 145.9131226, 145.9131226, 17.189, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-148", 148, 88, 147.9168993, 147.9168993, 5.756, "Stable"));
        element.AddIsotope(new Isotope("Neodymium-150", 150, 90, 149.9209022, 149.9209022, 5.638, "Stable"));
    }

    private static void AddPromethiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pm");

        element.AddIsotope(new Isotope("Promethium-145", 145, 84, 144.9127559, 144.9127559, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Promethium-147", 147, 86, 146.9151450, 146.9151450, 0.0, "Unstable"));
    }

    private static void AddSamariumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sm");

        element.AddIsotope(new Isotope("Samarium-144", 144, 82, 143.9120065, 143.9120065, 3.07, "Stable"));
        element.AddIsotope(new Isotope("Samarium-147", 147, 85, 146.9149044, 146.9149044, 14.99, "Unstable"));
        element.AddIsotope(new Isotope("Samarium-148", 148, 86, 147.9148292, 147.9148292, 11.24, "Stable"));
        element.AddIsotope(new Isotope("Samarium-149", 149, 87, 148.9171921, 148.9171921, 13.82, "Stable"));
        element.AddIsotope(new Isotope("Samarium-150", 150, 88, 149.9172829, 149.9172829, 7.38, "Stable"));
        element.AddIsotope(new Isotope("Samarium-152", 152, 90, 151.9197397, 151.9197397, 26.75, "Stable"));
        element.AddIsotope(new Isotope("Samarium-154", 154, 92, 153.9222169, 153.9222169, 22.75, "Stable"));
    }
    private static void AddEuropiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Eu");

        element.AddIsotope(new Isotope("Europium-151", 151, 88, 150.9198578, 150.9198578, 47.81, "Stable"));
        element.AddIsotope(new Isotope("Europium-153", 153, 90, 152.9212380, 152.9212380, 52.19, "Stable"));
    }

    private static void AddGadoliniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Gd");

        element.AddIsotope(new Isotope("Gadolinium-152", 152, 88, 151.9197995, 151.9197995, 0.20, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-154", 154, 90, 153.9208741, 153.9208741, 2.18, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-155", 155, 91, 154.9226305, 154.9226305, 14.80, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-156", 156, 92, 155.9221312, 155.9221312, 20.47, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-157", 157, 93, 156.9239686, 156.9239686, 15.65, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-158", 158, 94, 157.9241123, 157.9241123, 24.84, "Stable"));
        element.AddIsotope(new Isotope("Gadolinium-160", 160, 96, 159.9270624, 159.9270624, 21.86, "Stable"));
    }

    private static void AddTerbiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Tb");

        element.AddIsotope(new Isotope("Terbium-159", 159, 94, 158.9253547, 158.9253547, 100.0, "Stable"));
    }

    private static void AddDysprosiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Dy");

        element.AddIsotope(new Isotope("Dysprosium-156", 156, 90, 155.9242847, 155.9242847, 0.056, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-158", 158, 92, 157.9244159, 157.9244159, 0.095, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-160", 160, 94, 159.9252046, 159.9252046, 2.329, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-161", 161, 95, 160.9269405, 160.9269405, 18.889, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-162", 162, 96, 161.9268056, 161.9268056, 25.475, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-163", 163, 97, 162.9287383, 162.9287383, 24.896, "Stable"));
        element.AddIsotope(new Isotope("Dysprosium-164", 164, 98, 163.9291819, 163.9291819, 28.260, "Stable"));
    }

    private static void AddHolmiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ho");

        element.AddIsotope(new Isotope("Holmium-165", 165, 98, 164.9303288, 164.9303288, 100.0, "Stable"));
    }

    private static void AddErbiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Er");

        element.AddIsotope(new Isotope("Erbium-162", 162, 94, 161.9287884, 161.9287884, 0.139, "Stable"));
        element.AddIsotope(new Isotope("Erbium-164", 164, 96, 163.9292088, 163.9292088, 1.601, "Stable"));
        element.AddIsotope(new Isotope("Erbium-166", 166, 98, 165.9302995, 165.9302995, 33.503, "Stable"));
        element.AddIsotope(new Isotope("Erbium-167", 167, 99, 166.9320546, 166.9320546, 22.869, "Stable"));
        element.AddIsotope(new Isotope("Erbium-168", 168, 100, 167.9323767, 167.9323767, 26.978, "Stable"));
        element.AddIsotope(new Isotope("Erbium-170", 170, 102, 169.9354702, 169.9354702, 14.910, "Stable"));
    }

    private static void AddThuliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Tm");

        element.AddIsotope(new Isotope("Thulium-169", 169, 100, 168.9342179, 168.9342179, 100.0, "Stable"));
    }

    private static void AddYtterbiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Yb");

        element.AddIsotope(new Isotope("Ytterbium-168", 168, 98, 167.9338896, 167.9338896, 0.123, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-170", 170, 100, 169.9347664, 169.9347664, 2.982, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-171", 171, 101, 170.9363302, 170.9363302, 14.086, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-172", 172, 102, 171.9363859, 171.9363859, 21.686, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-173", 173, 103, 172.9382151, 172.9382151, 16.103, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-174", 174, 104, 173.9388664, 173.9388664, 32.025, "Stable"));
        element.AddIsotope(new Isotope("Ytterbium-176", 176, 106, 175.9425764, 175.9425764, 12.996, "Stable"));
    }

    private static void AddLutetiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Lu");

        element.AddIsotope(new Isotope("Lutetium-175", 175, 104, 174.9407752, 174.9407752, 97.401, "Stable"));
        element.AddIsotope(new Isotope("Lutetium-176", 176, 105, 175.9426897, 175.9426897, 2.599, "Unstable"));
    }

    private static void AddHafniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Hf");

        element.AddIsotope(new Isotope("Hafnium-174", 174, 102, 173.9400461, 173.9400461, 0.16, "Stable"));
        element.AddIsotope(new Isotope("Hafnium-176", 176, 104, 175.9414076, 175.9414076, 5.26, "Stable"));
        element.AddIsotope(new Isotope("Hafnium-177", 177, 105, 176.9432277, 176.9432277, 18.60, "Stable"));
        element.AddIsotope(new Isotope("Hafnium-178", 178, 106, 177.9437058, 177.9437058, 27.28, "Stable"));
        element.AddIsotope(new Isotope("Hafnium-179", 179, 107, 178.9458232, 178.9458232, 13.62, "Stable"));
        element.AddIsotope(new Isotope("Hafnium-180", 180, 108, 179.9465570, 179.9465570, 35.08, "Stable"));
    }

    private static void AddTantalumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ta");

        element.AddIsotope(new Isotope("Tantalum-180", 180, 107, 179.9474648, 179.9474648, 0.012, "Unstable"));
        element.AddIsotope(new Isotope("Tantalum-181", 181, 108, 180.9479958, 180.9479958, 99.988, "Stable"));
    }

    private static void AddTungstenIsotopes(PeriodicTable table)
    {
        Element element = table.Search("W");

        element.AddIsotope(new Isotope("Tungsten-180", 180, 106, 179.9467108, 179.9467108, 0.12, "Stable"));
        element.AddIsotope(new Isotope("Tungsten-182", 182, 108, 181.9482039, 181.9482039, 26.50, "Stable"));
        element.AddIsotope(new Isotope("Tungsten-183", 183, 109, 182.9502228, 182.9502228, 14.31, "Stable"));
        element.AddIsotope(new Isotope("Tungsten-184", 184, 110, 183.9509309, 183.9509309, 30.64, "Stable"));
        element.AddIsotope(new Isotope("Tungsten-186", 186, 112, 185.9543628, 185.9543628, 28.43, "Stable"));
    }

    private static void AddRheniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Re");

        element.AddIsotope(new Isotope("Rhenium-185", 185, 110, 184.9529545, 184.9529545, 37.40, "Stable"));
        element.AddIsotope(new Isotope("Rhenium-187", 187, 112, 186.9557501, 186.9557501, 62.60, "Unstable"));
    }
    private static void AddOsmiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Os");

        element.AddIsotope(new Isotope("Osmium-184", 184, 108, 183.9524885, 183.9524885, 0.02, "Stable"));
        element.AddIsotope(new Isotope("Osmium-186", 186, 110, 185.9538350, 185.9538350, 1.59, "Stable"));
        element.AddIsotope(new Isotope("Osmium-187", 187, 111, 186.9557474, 186.9557474, 1.96, "Stable"));
        element.AddIsotope(new Isotope("Osmium-188", 188, 112, 187.9558352, 187.9558352, 13.24, "Stable"));
        element.AddIsotope(new Isotope("Osmium-189", 189, 113, 188.9581442, 188.9581442, 16.15, "Stable"));
        element.AddIsotope(new Isotope("Osmium-190", 190, 114, 189.9584437, 189.9584437, 26.26, "Stable"));
        element.AddIsotope(new Isotope("Osmium-192", 192, 116, 191.9614770, 191.9614770, 40.78, "Stable"));
    }

    private static void AddIridiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ir");

        element.AddIsotope(new Isotope("Iridium-191", 191, 114, 190.9605893, 190.9605893, 37.3, "Stable"));
        element.AddIsotope(new Isotope("Iridium-193", 193, 116, 192.9629216, 192.9629216, 62.7, "Stable"));
    }

    private static void AddPlatinumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pt");

        element.AddIsotope(new Isotope("Platinum-190", 190, 112, 189.9599297, 189.9599297, 0.012, "Stable"));
        element.AddIsotope(new Isotope("Platinum-192", 192, 114, 191.9610387, 191.9610387, 0.782, "Stable"));
        element.AddIsotope(new Isotope("Platinum-194", 194, 116, 193.9626809, 193.9626809, 32.967, "Stable"));
        element.AddIsotope(new Isotope("Platinum-195", 195, 117, 194.9647917, 194.9647917, 33.832, "Stable"));
        element.AddIsotope(new Isotope("Platinum-196", 196, 118, 195.9649521, 195.9649521, 25.242, "Stable"));
        element.AddIsotope(new Isotope("Platinum-198", 198, 120, 197.9678949, 197.9678949, 7.163, "Stable"));
    }


    private static void AddGoldIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Au");

        element.AddIsotope(new Isotope("Gold-197", 197, 118, 196.9665688, 196.9665688, 100.0, "Stable"));
    }

    private static void AddMercuryIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Hg");

        element.AddIsotope(new Isotope("Mercury-196", 196, 116, 195.9658326, 195.9658326, 0.15, "Stable"));
        element.AddIsotope(new Isotope("Mercury-198", 198, 118, 197.9667686, 197.9667686, 9.97, "Stable"));
        element.AddIsotope(new Isotope("Mercury-199", 199, 119, 198.9682806, 198.9682806, 16.87, "Stable"));
        element.AddIsotope(new Isotope("Mercury-200", 200, 120, 199.9683266, 199.9683266, 23.10, "Stable"));
        element.AddIsotope(new Isotope("Mercury-201", 201, 121, 200.9703028, 200.9703028, 13.18, "Stable"));
        element.AddIsotope(new Isotope("Mercury-202", 202, 122, 201.9706434, 201.9706434, 29.86, "Stable"));
        element.AddIsotope(new Isotope("Mercury-204", 204, 124, 203.9734940, 203.9734940, 6.87, "Stable"));
    }
    private static void AddThalliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Tl");

        element.AddIsotope(new Isotope("Thallium-203", 203, 122, 202.9723446, 202.9723446, 29.52, "Stable"));
        element.AddIsotope(new Isotope("Thallium-205", 205, 124, 204.9744278, 204.9744278, 70.48, "Stable"));
    }

    private static void AddLeadIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pb");

        element.AddIsotope(new Isotope("Lead-204", 204, 122, 203.9730440, 203.9730440, 1.4, "Stable"));
        element.AddIsotope(new Isotope("Lead-206", 206, 124, 205.9744657, 205.9744657, 24.1, "Stable"));
        element.AddIsotope(new Isotope("Lead-207", 207, 125, 206.9758973, 206.9758973, 22.1, "Stable"));
        element.AddIsotope(new Isotope("Lead-208", 208, 126, 207.9766525, 207.9766525, 52.4, "Stable"));
    }
    
    private static void AddBismuthIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Bi");

        element.AddIsotope(new Isotope("Bismuth-209", 209, 126, 208.9803991, 208.9803991, 100.0, "Unstable"));
    }

    private static void AddPoloniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Po");

        element.AddIsotope(new Isotope("Polonium-209", 209, 125, 208.9824308, 208.9824308, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Polonium-210", 210, 126, 209.9828741, 209.9828741, 0.0, "Unstable"));
    }

    private static void AddAstatineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("At");

        element.AddIsotope(new Isotope("Astatine-210", 210, 125, 209.9871480, 209.9871480, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Astatine-211", 211, 126, 210.9874966, 210.9874966, 0.0, "Unstable"));
    }

    private static void AddRadonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Rn");

        element.AddIsotope(new Isotope("Radon-211", 211, 125, 210.9906011, 210.9906011, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Radon-220", 220, 134, 220.0113941, 220.0113941, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Radon-222", 222, 136, 222.0175782, 222.0175782, 0.0, "Unstable"));
    }

    private static void AddFranciumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Fr");

        element.AddIsotope(new Isotope("Francium-221", 221, 134, 221.0142558, 221.0142558, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Francium-223", 223, 136, 223.0197359, 223.0197359, 0.0, "Unstable"));
    }

    private static void AddRadiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ra");

        element.AddIsotope(new Isotope("Radium-223", 223, 135, 223.0185023, 223.0185023, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Radium-224", 224, 136, 224.0202120, 224.0202120, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Radium-226", 226, 138, 226.0254103, 226.0254103, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Radium-228", 228, 140, 228.0310707, 228.0310707, 0.0, "Unstable"));
    }
    private static void AddActiniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ac");

        element.AddIsotope(new Isotope("Actinium-225", 225, 136, 225.0232291, 225.0232291, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Actinium-227", 227, 138, 227.0277523, 227.0277523, 0.0, "Unstable"));
    }
    private static void AddThoriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Th");

        element.AddIsotope(new Isotope("Thorium-230", 230, 140, 230.0331341, 230.0331341, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Thorium-232", 232, 142, 232.0380558, 232.0380558, 100.0, "Unstable"));
    }

    private static void AddProtactiniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pa");

        element.AddIsotope(new Isotope("Protactinium-231", 231, 140, 231.0358842, 231.0358842, 100.0, "Unstable"));
        element.AddIsotope(new Isotope("Protactinium-233", 233, 142, 233.0402473, 233.0402473, 0.0, "Unstable"));
    }

    private static void AddUraniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("U");

        element.AddIsotope(new Isotope("Uranium-234", 234, 142, 234.0409523, 234.0409523, 0.0054, "Unstable"));
        element.AddIsotope(new Isotope("Uranium-235", 235, 143, 235.0439301, 235.0439301, 0.7204, "Unstable"));
        element.AddIsotope(new Isotope("Uranium-238", 238, 146, 238.0507884, 238.0507884, 99.2742, "Unstable"));
    }

    private static void AddNeptuniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Np");

        element.AddIsotope(new Isotope("Neptunium-237", 237, 144, 237.0481736, 237.0481736, 0.0, "Unstable"));
    }

    private static void AddPlutoniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Pu");

        element.AddIsotope(new Isotope("Plutonium-238", 238, 144, 238.0495601, 238.0495601, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Plutonium-239", 239, 145, 239.0521636, 239.0521636, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Plutonium-240", 240, 146, 240.0538138, 240.0538138, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Plutonium-241", 241, 147, 241.0568517, 241.0568517, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Plutonium-242", 242, 148, 242.0587428, 242.0587428, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Plutonium-244", 244, 150, 244.0642053, 244.0642053, 0.0, "Unstable"));
    }

    private static void AddAmericiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Am");

        element.AddIsotope(new Isotope("Americium-241", 241, 146, 241.0568293, 241.0568293, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Americium-243", 243, 148, 243.0613813, 243.0613813, 0.0, "Unstable"));
    }

    private static void AddCuriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cm");

        element.AddIsotope(new Isotope("Curium-242", 242, 146, 242.0588360, 242.0588360, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Curium-244", 244, 148, 244.0627528, 244.0627528, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Curium-245", 245, 149, 245.0654915, 245.0654915, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Curium-246", 246, 150, 246.0672238, 246.0672238, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Curium-247", 247, 151, 247.0703541, 247.0703541, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Curium-248", 248, 152, 248.0723499, 248.0723499, 0.0, "Unstable"));
    }

    private static void AddBerkeliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Bk");

        element.AddIsotope(new Isotope("Berkelium-247", 247, 150, 247.0703071, 247.0703071, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Berkelium-249", 249, 152, 249.0749877, 249.0749877, 0.0, "Unstable"));
    }

    private static void AddCaliforniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cf");

        element.AddIsotope(new Isotope("Californium-249", 249, 151, 249.0748539, 249.0748539, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Californium-250", 250, 152, 250.0764062, 250.0764062, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Californium-251", 251, 153, 251.0795886, 251.0795886, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Californium-252", 252, 154, 252.0816272, 252.0816272, 0.0, "Unstable"));
    }

    private static void AddEinsteiniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Es");

        element.AddIsotope(new Isotope("Einsteinium-252", 252, 153, 252.0829800, 252.0829800, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Einsteinium-253", 253, 154, 253.0848247, 253.0848247, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Einsteinium-254", 254, 155, 254.0880222, 254.0880222, 0.0, "Unstable"));
    }

    private static void AddFermiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Fm");

        element.AddIsotope(new Isotope("Fermium-255", 255, 155, 255.0899620, 255.0899620, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Fermium-257", 257, 157, 257.0951061, 257.0951061, 0.0, "Unstable"));
    }

    private static void AddMendeleviumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Md");

        element.AddIsotope(new Isotope("Mendelevium-256", 256, 155, 256.0940500, 256.0940500, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Mendelevium-258", 258, 157, 258.0984315, 258.0984315, 0.0, "Unstable"));
    }

    private static void AddNobeliumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("No");

        element.AddIsotope(new Isotope("Nobelium-253", 253, 151, 253.0905628, 253.0905628, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Nobelium-255", 255, 153, 255.0931914, 255.0931914, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Nobelium-259", 259, 157, 259.1010300, 259.1010300, 0.0, "Unstable"));
    }

    private static void AddLawrenciumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Lr");

        element.AddIsotope(new Isotope("Lawrencium-260", 260, 157, 260.1055040, 260.1055040, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Lawrencium-262", 262, 159, 262.1096100, 262.1096100, 0.0, "Unstable"));
    }

    private static void AddRutherfordiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Rf");

        element.AddIsotope(new Isotope("Rutherfordium-261", 261, 157, 261.1087699, 261.1087699, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Rutherfordium-267", 267, 163, 267.1217900, 267.1217900, 0.0, "Unstable"));
    }

    private static void AddDubniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Db");

        element.AddIsotope(new Isotope("Dubnium-268", 268, 163, 268.1256700, 268.1256700, 0.0, "Unstable"));
    }

    private static void AddSeaborgiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Sg");

        element.AddIsotope(new Isotope("Seaborgium-269", 269, 163, 269.1286300, 269.1286300, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Seaborgium-271", 271, 165, 271.1339300, 271.1339300, 0.0, "Unstable"));
    }

    private static void AddBohriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Bh");

        element.AddIsotope(new Isotope("Bohrium-270", 270, 163, 270.1333600, 270.1333600, 0.0, "Unstable"));
    }

    private static void AddHassiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Hs");

        element.AddIsotope(new Isotope("Hassium-270", 270, 162, 270.1342900, 270.1342900, 0.0, "Unstable"));
        element.AddIsotope(new Isotope("Hassium-277", 277, 169, 277.1519000, 277.1519000, 0.0, "Unstable"));
    }

    private static void AddMeitneriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Mt");

        element.AddIsotope(new Isotope("Meitnerium-278", 278, 169, 278.1563100, 278.1563100, 0.0, "Unstable"));
    }

    private static void AddDarmstadtiumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ds");

        element.AddIsotope(new Isotope("Darmstadtium-281", 281, 171, 281.1645100, 281.1645100, 0.0, "Unstable"));
    }

    private static void AddRoentgeniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Rg");

        element.AddIsotope(new Isotope("Roentgenium-282", 282, 171, 282.1691200, 282.1691200, 0.0, "Unstable"));
    }

    private static void AddCoperniciumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Cn");

        element.AddIsotope(new Isotope("Copernicium-285", 285, 173, 285.1771200, 285.1771200, 0.0, "Unstable"));
    }

    private static void AddNihoniumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Nh");

        element.AddIsotope(new Isotope("Nihonium-286", 286, 173, 286.1822100, 286.1822100, 0.0, "Unstable"));
    }

    private static void AddFleroviumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Fl");

        element.AddIsotope(new Isotope("Flerovium-289", 289, 175, 289.1904200, 289.1904200, 0.0, "Unstable"));
    }

    private static void AddMoscoviumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Mc");

        element.AddIsotope(new Isotope("Moscovium-290", 290, 175, 290.1967900, 290.1967900, 0.0, "Unstable"));
    }

    private static void AddLivermoriumIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Lv");

        element.AddIsotope(new Isotope("Livermorium-293", 293, 177, 293.2044900, 293.2044900, 0.0, "Unstable"));
    }

    private static void AddTennessineIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Ts");

        element.AddIsotope(new Isotope("Tennessine-294", 294, 177, 294.2104600, 294.2104600, 0.0, "Unstable"));
    }

    private static void AddOganessonIsotopes(PeriodicTable table)
    {
        Element element = table.Search("Og");

        element.AddIsotope(new Isotope("Oganesson-294", 294, 176, 294.2139800, 294.2139800, 0.0, "Unstable"));
    }

}
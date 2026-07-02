public static class ElectricalPropertyData
{
    public static void AddElectricalPropertyData(PeriodicTable table)
    {
        AddHydrogenElectricalPropertyData(table);
        AddHeliumElectricalPropertyData(table);
        AddLithiumElectricalPropertyData(table);
        AddBerylliumElectricalPropertyData(table);
        AddBoronElectricalPropertyData(table);
        AddCarbonElectricalPropertyData(table);
        AddNitrogenElectricalPropertyData(table);
        AddOxygenElectricalPropertyData(table);
        AddFluorineElectricalPropertyData(table);
        AddNeonElectricalPropertyData(table);
        AddSodiumElectricalPropertyData(table);
        AddMagnesiumElectricalPropertyData(table);
        AddAluminumElectricalPropertyData(table);
        AddSiliconElectricalPropertyData(table);
        AddPhosphorusElectricalPropertyData(table);
        AddSulfurElectricalPropertyData(table);
        AddChlorineElectricalPropertyData(table);
        AddArgonElectricalPropertyData(table);
        AddPotassiumElectricalPropertyData(table);
        AddCalciumElectricalPropertyData(table);
        AddScandiumElectricalPropertyData(table);
        AddTitaniumElectricalPropertyData(table);
        AddVanadiumElectricalPropertyData(table);
        AddChromiumElectricalPropertyData(table);
        AddManganeseElectricalPropertyData(table);
        AddIronElectricalPropertyData(table);
        AddCobaltElectricalPropertyData(table);
        AddNickelElectricalPropertyData(table);
        AddCopperElectricalPropertyData(table);
        AddZincElectricalPropertyData(table);
        AddGalliumElectricalPropertyData(table);
        AddGermaniumElectricalPropertyData(table);
        AddArsenicElectricalPropertyData(table);
        AddSeleniumElectricalPropertyData(table);
        AddBromineElectricalPropertyData(table);
        AddKryptonElectricalPropertyData(table);
        AddRubidiumElectricalPropertyData(table);
        AddStrontiumElectricalPropertyData(table);
        AddYttriumElectricalPropertyData(table);
        AddZirconiumElectricalPropertyData(table);
        AddNiobiumElectricalPropertyData(table);
        AddMolybdenumElectricalPropertyData(table);
        AddTechnetiumElectricalPropertyData(table);
        AddRutheniumElectricalPropertyData(table);
        AddRhodiumElectricalPropertyData(table);
        AddPalladiumElectricalPropertyData(table);
        AddSilverElectricalPropertyData(table);
        AddCadmiumElectricalPropertyData(table);
        AddIndiumElectricalPropertyData(table);
        AddTinElectricalPropertyData(table);
        AddAntimonyElectricalPropertyData(table);
        AddTelluriumElectricalPropertyData(table);
        AddIodineElectricalPropertyData(table);
        AddXenonElectricalPropertyData(table);
        AddCesiumElectricalPropertyData(table);
        AddBariumElectricalPropertyData(table);
        AddLanthanumElectricalPropertyData(table);
        AddCeriumElectricalPropertyData(table);
        AddPraseodymiumElectricalPropertyData(table);
        AddNeodymiumElectricalPropertyData(table);
        AddPromethiumElectricalPropertyData(table);
        AddSamariumElectricalPropertyData(table);
        AddEuropiumElectricalPropertyData(table);
        AddGadoliniumElectricalPropertyData(table);
        AddTerbiumElectricalPropertyData(table);
        AddDysprosiumElectricalPropertyData(table);
        AddHolmiumElectricalPropertyData(table);
        AddErbiumElectricalPropertyData(table);
        AddThuliumElectricalPropertyData(table);
        AddYtterbiumElectricalPropertyData(table);
        AddLutetiumElectricalPropertyData(table);
        AddHafniumElectricalPropertyData(table);
        AddTantalumElectricalPropertyData(table);
        AddTungstenElectricalPropertyData(table);
        AddRheniumElectricalPropertyData(table);
        AddOsmiumElectricalPropertyData(table);
        AddIridiumElectricalPropertyData(table);
        AddPlatinumElectricalPropertyData(table);
        AddGoldElectricalPropertyData(table);
        AddMercuryElectricalPropertyData(table);
        AddThalliumElectricalPropertyData(table);
        AddLeadElectricalPropertyData(table);
        AddBismuthElectricalPropertyData(table);
        AddPoloniumElectricalPropertyData(table);
        AddAstatineElectricalPropertyData(table);
        AddRadonElectricalPropertyData(table);
        AddFranciumElectricalPropertyData(table);
        AddRadiumElectricalPropertyData(table);
        AddActiniumElectricalPropertyData(table);
        AddThoriumElectricalPropertyData(table);
        AddProtactiniumElectricalPropertyData(table);
        AddUraniumElectricalPropertyData(table);
        AddNeptuniumElectricalPropertyData(table);
        AddPlutoniumElectricalPropertyData(table);
        AddAmericiumElectricalPropertyData(table);
        AddCuriumElectricalPropertyData(table);
        AddBerkeliumElectricalPropertyData(table);
        AddCaliforniumElectricalPropertyData(table);
        AddEinsteiniumElectricalPropertyData(table);
        AddFermiumElectricalPropertyData(table);
        AddMendeleviumElectricalPropertyData(table);
        AddNobeliumElectricalPropertyData(table);
        AddLawrenciumElectricalPropertyData(table);
        AddRutherfordiumElectricalPropertyData(table);
        AddDubniumElectricalPropertyData(table);
        AddSeaborgiumElectricalPropertyData(table);
        AddBohriumElectricalPropertyData(table);
        AddHassiumElectricalPropertyData(table);
        AddMeitneriumElectricalPropertyData(table);
        AddDarmstadtiumElectricalPropertyData(table);
        AddRoentgeniumElectricalPropertyData(table);
        AddCoperniciumElectricalPropertyData(table);
        AddNihoniumElectricalPropertyData(table);
        AddFleroviumElectricalPropertyData(table);
        AddMoscoviumElectricalPropertyData(table);
        AddLivermoriumElectricalPropertyData(table);
        AddTennessineElectricalPropertyData(table);
        AddOganessonElectricalPropertyData(table);
    }

    private static void AddHydrogenElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("H");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000022, 1.00026);  
    }

    private static void AddHeliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("He");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.000068);  
    }

    private static void AddLithiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Li");
        element.ElectricalProperties = new ElectricalProperties(1.08e7, 9.28e-8, 1.000021, 1.000057);  
    }

    private static void AddBerylliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Li");
        element.ElectricalProperties = new ElectricalProperties(2.50e7, 4.00e-8, 1.000012, 1.000065);  
    }

    private static void AddBoronElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("B");
        element.ElectricalProperties = new ElectricalProperties(1.00e-4, 1.00e4, 0.999998, 1.00011);  
    }

    private static void AddCarbonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("C");
        element.ElectricalProperties = new ElectricalProperties(1.00e5, 1.00e-5, 0.999995, 1.00054);  
    }

    private static void AddNitrogenElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("N");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 0.999999, 1.00054);
    }

    private static void AddOxygenElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("O");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.00019, 1.00049);
    }

    private static void AddFluorineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("F");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000001, 1.00056);
    }

    private static void AddNeonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ne");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.000067);
    }

    private static void AddSodiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Na");
        element.ElectricalProperties = new ElectricalProperties(2.10e7, 4.76e-8, 1.000013, 1.00008);
    }

    private static void AddMagnesiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mg");
        element.ElectricalProperties = new ElectricalProperties(2.30e7, 4.35e-8, 1.000012, 1.00006);
    }

    private static void AddAluminumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Al");
        element.ElectricalProperties = new ElectricalProperties(3.77e7, 2.65e-8, 1.000022, 1.00007);
    }

    private static void AddSiliconElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Si");
        element.ElectricalProperties = new ElectricalProperties(4.35e-4, 2.30e3, 1.000000, 11.7);
    }

    private static void AddPhosphorusElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("P");
        element.ElectricalProperties = new ElectricalProperties(1.00e-12, 1.00e12, 0.999999, 1.00010);
    }

    private static void AddSulfurElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("S");
        element.ElectricalProperties = new ElectricalProperties(5.00e-16, 2.00e15, 0.999998, 1.00008);
    }

    private static void AddChlorineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cl");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 0.999999, 1.00057);
    }

    private static void AddArgonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ar");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.00052);
    }

    private static void AddPotassiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("K");
        element.ElectricalProperties = new ElectricalProperties(1.39e7, 7.20e-8, 1.000022, 1.00006);
    }

    private static void AddCalciumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ca");
        element.ElectricalProperties = new ElectricalProperties(2.98e7, 3.36e-8, 1.000040, 1.00005);
    }

    private static void AddScandiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sc");
        element.ElectricalProperties = new ElectricalProperties(1.77e6, 5.65e-7, 1.000120, 1.00004);
    }

    private static void AddTitaniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ti");
        element.ElectricalProperties = new ElectricalProperties(2.38e6, 4.20e-7, 1.000180, 1.00004);
    }

    private static void AddVanadiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("V");
        element.ElectricalProperties = new ElectricalProperties(4.90e6, 2.04e-7, 1.00035, 1.00004);
    }

    private static void AddChromiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cr");
        element.ElectricalProperties = new ElectricalProperties(7.90e6, 1.27e-7, 1.00025, 1.00004);
    }

    private static void AddManganeseElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mn");
        element.ElectricalProperties = new ElectricalProperties(6.90e5, 1.45e-6, 1.00090, 1.00004);
    }

    private static void AddIronElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fe");
        element.ElectricalProperties = new ElectricalProperties(1.00e7, 1.00e-7, 5000.0, 1.00004);
    }

    private static void AddCobaltElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Co");
        element.ElectricalProperties = new ElectricalProperties(1.70e7, 5.90e-8, 250.0, 1.00004);
    }

    private static void AddNickelElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ni");
        element.ElectricalProperties = new ElectricalProperties(1.43e7, 6.99e-8, 600.0, 1.00004);
    }

    private static void AddCopperElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cu");
        element.ElectricalProperties = new ElectricalProperties(5.96e7, 1.68e-8, 0.999994, 1.0);
    }

    private static void AddZincElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Zn");
        element.ElectricalProperties = new ElectricalProperties(1.69e7, 5.92e-8, 0.999998, 1.0);
    }

    private static void AddGalliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ga");
        element.ElectricalProperties = new ElectricalProperties(7.10e6, 1.41e-7, 1.000002, 1.0);
    }

    private static void AddGermaniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ge");
        element.ElectricalProperties = new ElectricalProperties(2.17, 4.60e-1, 1.000000, 16.0);
    }

    private static void AddArsenicElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("As");
        element.ElectricalProperties = new ElectricalProperties(3.30e5, 3.03e-6, 1.000000, 1.0);
    }

    private static void AddSeleniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Se");
        element.ElectricalProperties = new ElectricalProperties(1.00e-6, 1.00e6, 1.000000, 6.0);
    }

    private static void AddBromineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Br");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 0.999999, 1.0010);
    }

    private static void AddKryptonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Kr");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.0014);
    }

    private static void AddRubidiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rb");
        element.ElectricalProperties = new ElectricalProperties(8.33e6, 1.20e-7, 1.000034, 1.0);
    }

    private static void AddStrontiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sr");
        element.ElectricalProperties = new ElectricalProperties(7.70e6, 1.30e-7, 1.000090, 1.0);
    }

    private static void AddYttriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Y");
        element.ElectricalProperties = new ElectricalProperties(1.82e6, 5.50e-7, 1.00025, 1.0);
    }

    private static void AddZirconiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Zr");
        element.ElectricalProperties = new ElectricalProperties(2.36e6, 4.21e-7, 1.00018, 1.0);
    }

    private static void AddNiobiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nb");
        element.ElectricalProperties = new ElectricalProperties(6.70e6, 1.49e-7, 1.00025, 1.0);
    }

    private static void AddMolybdenumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mo");
        element.ElectricalProperties = new ElectricalProperties(1.87e7, 5.34e-8, 1.00012, 1.0);
    }

    private static void AddTechnetiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tc");
        element.ElectricalProperties = new ElectricalProperties(2.00e6, 5.00e-7, 1.00010, 1.0);
    }

    private static void AddRutheniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ru");
        element.ElectricalProperties = new ElectricalProperties(1.37e7, 7.10e-8, 1.00006, 1.0);
    }

    private static void AddRhodiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rh");
        element.ElectricalProperties = new ElectricalProperties(2.30e7, 4.35e-8, 1.00005, 1.0);
    }

    private static void AddPalladiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pd");
        element.ElectricalProperties = new ElectricalProperties(9.50e6, 1.05e-7, 1.00007, 1.0);
    }

    private static void AddSilverElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ag");
        element.ElectricalProperties = new ElectricalProperties(6.30e7, 1.59e-8, 0.999974, 1.0);
    }

    private static void AddCadmiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cd");
        element.ElectricalProperties = new ElectricalProperties(1.46e7, 6.84e-8, 0.999990, 1.0);
    }

    private static void AddIndiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("In");
        element.ElectricalProperties = new ElectricalProperties(1.20e7, 8.37e-8, 1.000001, 1.0);
    }

    private static void AddTinElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sn");
        element.ElectricalProperties = new ElectricalProperties(9.17e6, 1.09e-7, 0.999998, 1.0);
    }

    private static void AddAntimonyElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sb");
        element.ElectricalProperties = new ElectricalProperties(2.50e6, 4.00e-7, 1.000000, 1.0);
    }

    private static void AddTelluriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Te");
        element.ElectricalProperties = new ElectricalProperties(2.00, 5.00e-1, 1.000000, 24.0);
    }

    private static void AddIodineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("I");
        element.ElectricalProperties = new ElectricalProperties(1.00e-8, 1.00e8, 1.000000, 1.0);
    }

    private static void AddXenonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Xe");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.0014);
    }

    private static void AddCesiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cs");
        element.ElectricalProperties = new ElectricalProperties(4.89e6, 2.05e-7, 1.000040, 1.0);
    }

    private static void AddBariumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ba");
        element.ElectricalProperties = new ElectricalProperties(3.00e6, 3.33e-7, 1.000200, 1.0);
    }

    private static void AddLanthanumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("La");
        element.ElectricalProperties = new ElectricalProperties(1.60e6, 6.25e-7, 1.000400, 1.0);
    }

    private static void AddCeriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ce");
        element.ElectricalProperties = new ElectricalProperties(1.15e6, 8.70e-7, 1.000600, 1.0);
    }

    private static void AddPraseodymiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pr");
        element.ElectricalProperties = new ElectricalProperties(1.25e6, 8.00e-7, 1.000500, 1.0);
    }

    private static void AddNeodymiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nd");
        element.ElectricalProperties = new ElectricalProperties(1.56e6, 6.40e-7, 1.000500, 1.0);
    }

    private static void AddPromethiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pm");
        element.ElectricalProperties = new ElectricalProperties(1.30e6, 7.69e-7, 1.000500, 1.0);
    }

    private static void AddSamariumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sm");
        element.ElectricalProperties = new ElectricalProperties(9.10e5, 1.10e-6, 1.000800, 1.0);
    }

    private static void AddEuropiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Eu");
        element.ElectricalProperties = new ElectricalProperties(8.30e5, 1.20e-6, 1.001500, 1.0);
    }

    private static void AddGadoliniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Gd");
        element.ElectricalProperties = new ElectricalProperties(7.70e5, 1.30e-6, 8.0, 1.0);
    }

    private static void AddTerbiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tb");
        element.ElectricalProperties = new ElectricalProperties(8.00e5, 1.25e-6, 12.0, 1.0);
    }

    private static void AddDysprosiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Dy");
        element.ElectricalProperties = new ElectricalProperties(9.10e5, 1.10e-6, 15.0, 1.0);
    }

    private static void AddHolmiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ho");
        element.ElectricalProperties = new ElectricalProperties(9.50e5, 1.05e-6, 6.0, 1.0);
    }

    private static void AddErbiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Er");
        element.ElectricalProperties = new ElectricalProperties(1.05e6, 9.52e-7, 4.0, 1.0);
    }

    private static void AddThuliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tm");
        element.ElectricalProperties = new ElectricalProperties(1.10e6, 9.09e-7, 2.0, 1.0);
    }

    private static void AddYtterbiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Yb");
        element.ElectricalProperties = new ElectricalProperties(3.50e6, 2.86e-7, 1.000300, 1.0);
    }
    private static void AddLutetiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lu");
        element.ElectricalProperties = new ElectricalProperties(1.85e6, 5.41e-7, 1.000200, 1.0);
    }

    private static void AddHafniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hf");
        element.ElectricalProperties = new ElectricalProperties(3.30e6, 3.03e-7, 1.000180, 1.0);
    }

    private static void AddTantalumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ta");
        element.ElectricalProperties = new ElectricalProperties(7.40e6, 1.35e-7, 1.000080, 1.0);
    }

    private static void AddTungstenElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("W");
        element.ElectricalProperties = new ElectricalProperties(1.79e7, 5.60e-8, 1.000070, 1.0);
    }

    private static void AddRheniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Re");
        element.ElectricalProperties = new ElectricalProperties(5.60e6, 1.79e-7, 1.000060, 1.0);
    }

    private static void AddOsmiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Os");
        element.ElectricalProperties = new ElectricalProperties(1.09e7, 9.17e-8, 1.000050, 1.0);
    }

    private static void AddIridiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ir");
        element.ElectricalProperties = new ElectricalProperties(2.18e7, 4.59e-8, 1.000050, 1.0);
    }

    private static void AddPlatinumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pt");
        element.ElectricalProperties = new ElectricalProperties(9.43e6, 1.06e-7, 1.000030, 1.0);
    }

    private static void AddGoldElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Au");
        element.ElectricalProperties = new ElectricalProperties(4.10e7, 2.44e-8, 0.999965, 1.0);
    }

    private static void AddMercuryElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hg");
        element.ElectricalProperties = new ElectricalProperties(1.04e6, 9.60e-7, 0.999968, 1.0);
    }

    private static void AddThalliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tl");
        element.ElectricalProperties = new ElectricalProperties(8.70e6, 1.15e-7, 1.000010, 1.0);
    }

    private static void AddLeadElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pb");
        element.ElectricalProperties = new ElectricalProperties(4.80e6, 2.08e-7, 0.999983, 1.0);
    }

    private static void AddBismuthElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bi");
        element.ElectricalProperties = new ElectricalProperties(7.70e5, 1.30e-6, 0.999834, 1.0);
    }

    private static void AddPoloniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Po");
        element.ElectricalProperties = new ElectricalProperties(2.00e6, 5.00e-7, 1.000000, 1.0);
    }

    private static void AddAstatineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("At");
        element.ElectricalProperties = new ElectricalProperties(1.00e3, 1.00e-3, 1.000000, 1.0);
    }

    private static void AddRadonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rn");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.0011);
    }

    private static void AddFranciumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fr");
        element.ElectricalProperties = new ElectricalProperties(4.50e6, 2.22e-7, 1.000050, 1.0);
    }

    private static void AddRadiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ra");
        element.ElectricalProperties = new ElectricalProperties(3.00e6, 3.33e-7, 1.000300, 1.0);
    }

    private static void AddActiniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ac");
        element.ElectricalProperties = new ElectricalProperties(1.50e6, 6.67e-7, 1.000400, 1.0);
    }

    private static void AddThoriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Th");
        element.ElectricalProperties = new ElectricalProperties(6.70e6, 1.49e-7, 1.000100, 1.0);
    }

    private static void AddProtactiniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pa");
        element.ElectricalProperties = new ElectricalProperties(5.00e6, 2.00e-7, 1.000100, 1.0);
    }

    private static void AddUraniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("U");
        element.ElectricalProperties = new ElectricalProperties(3.50e6, 2.86e-7, 1.000030, 1.0);
    }

    private static void AddNeptuniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Np");
        element.ElectricalProperties = new ElectricalProperties(1.20e6, 8.33e-7, 1.000050, 1.0);
    }

    private static void AddPlutoniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pu");
        element.ElectricalProperties = new ElectricalProperties(6.70e5, 1.49e-6, 1.000020, 1.0);
    }

    private static void AddAmericiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Am");
        element.ElectricalProperties = new ElectricalProperties(8.00e5, 1.25e-6, 1.000050, 1.0);
    }

    private static void AddCuriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cm");
        element.ElectricalProperties = new ElectricalProperties(1.00e6, 1.00e-6, 1.000100, 1.0);
    }

    private static void AddBerkeliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bk");
        element.ElectricalProperties = new ElectricalProperties(9.00e5, 1.11e-6, 1.000100, 1.0);
    }

    private static void AddCaliforniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cf");
        element.ElectricalProperties = new ElectricalProperties(8.00e5, 1.25e-6, 1.000100, 1.0);
    }

    private static void AddEinsteiniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Es");
        element.ElectricalProperties = new ElectricalProperties(7.00e5, 1.43e-6, 1.000100, 1.0);
    }

    private static void AddFermiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fm");
        element.ElectricalProperties = new ElectricalProperties(6.00e5, 1.67e-6, 1.000100, 1.0);
    }

    private static void AddMendeleviumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Md");
        element.ElectricalProperties = new ElectricalProperties(5.00e5, 2.00e-6, 1.000100, 1.0);
    }

    private static void AddNobeliumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("No");
        element.ElectricalProperties = new ElectricalProperties(4.00e5, 2.50e-6, 1.000100, 1.0);
    }

    private static void AddLawrenciumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lr");
        element.ElectricalProperties = new ElectricalProperties(3.00e5, 3.33e-6, 1.000100, 1.0);
    }

    private static void AddRutherfordiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rf");
        element.ElectricalProperties = new ElectricalProperties(2.50e6, 4.00e-7, 1.000050, 1.0);
    }

    private static void AddDubniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Db");
        element.ElectricalProperties = new ElectricalProperties(2.00e6, 5.00e-7, 1.000050, 1.0);
    }

    private static void AddSeaborgiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sg");
        element.ElectricalProperties = new ElectricalProperties(1.80e6, 5.56e-7, 1.000050, 1.0);
    }

    private static void AddBohriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bh");
        element.ElectricalProperties = new ElectricalProperties(1.60e6, 6.25e-7, 1.000050, 1.0);
    }

    private static void AddHassiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hs");
        element.ElectricalProperties = new ElectricalProperties(1.40e6, 7.14e-7, 1.000050, 1.0);
    }

    private static void AddMeitneriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mt");
        element.ElectricalProperties = new ElectricalProperties(1.20e6, 8.33e-7, 1.000050, 1.0);
    }

    private static void AddDarmstadtiumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ds");
        element.ElectricalProperties = new ElectricalProperties(1.00e6, 1.00e-6, 1.000050, 1.0);
    }

    private static void AddRoentgeniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rg");
        element.ElectricalProperties = new ElectricalProperties(9.00e5, 1.11e-6, 1.000050, 1.0);
    }

    private static void AddCoperniciumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cn");
        element.ElectricalProperties = new ElectricalProperties(8.00e5, 1.25e-6, 1.000050, 1.0);
    }

    private static void AddNihoniumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nh");
        element.ElectricalProperties = new ElectricalProperties(5.00e5, 2.00e-6, 1.000020, 1.0);
    }

    private static void AddFleroviumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fl");
        element.ElectricalProperties = new ElectricalProperties(7.00e5, 1.43e-6, 1.000020, 1.0);
    }

    private static void AddMoscoviumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mc");
        element.ElectricalProperties = new ElectricalProperties(4.00e5, 2.50e-6, 1.000020, 1.0);
    }

    private static void AddLivermoriumElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lv");
        element.ElectricalProperties = new ElectricalProperties(3.00e5, 3.33e-6, 1.000020, 1.0);
    }

    private static void AddTennessineElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ts");
        element.ElectricalProperties = new ElectricalProperties(1.00e2, 1.00e-2, 1.000000, 1.0);
    }

    private static void AddOganessonElectricalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Og");
        element.ElectricalProperties = new ElectricalProperties(0.0, double.PositiveInfinity, 1.000000, 1.0008);
    }
}
public static class ElectronData
{
    public static void AddElectronConfigurations(PeriodicTable table)
    {
        AddHydrogenElectronData(table);
        AddHeliumElectronData(table);
        AddLithiumElectronData(table);
        AddBerylliumElectronData(table);
        AddBoronElectronData(table);
        AddCarbonElectronData(table);
        AddNitrogenElectronData(table);
        AddOxygenElectronData(table);
        AddFluorineElectronData(table);
        AddNeonElectronData(table);
        AddSodiumElectronData(table);
        AddMagnesiumElectronData(table);
        AddAluminumElectronData(table);
        AddSiliconElectronData(table);
        AddPhosphorusElectronData(table);
        AddSulfurElectronData(table);
        AddChlorineElectronData(table);
        AddArgonElectronData(table);
        AddPotassiumElectronData(table);
        AddCalciumElectronData(table);
        AddScandiumElectronData(table);
        AddTitaniumElectronData(table);
        AddVanadiumElectronData(table);
        AddChromiumElectronData(table);
        AddManganeseElectronData(table);
        AddIronElectronData(table);
        AddCobaltElectronData(table);
        AddNickelElectronData(table);
        AddCopperElectronData(table);
        AddZincElectronData(table);
        AddGalliumElectronData(table);
        AddGermaniumElectronData(table);
        AddArsenicElectronData(table);
        AddSeleniumElectronData(table);
        AddBromineElectronData(table);
        AddKryptonElectronData(table);
        AddRubidiumElectronData(table);
        AddStrontiumElectronData(table);
        AddYttriumElectronData(table);
        AddZirconiumElectronData(table);
        AddNiobiumElectronData(table);
        AddMolybdenumElectronData(table);
        AddTechnetiumElectronData(table);
        AddRutheniumElectronData(table);
        AddRhodiumElectronData(table);
        AddPalladiumElectronData(table);
        AddSilverElectronData(table);
        AddCadmiumElectronData(table);
        AddIndiumElectronData(table);
        AddTinElectronData(table);
        AddAntimonyElectronData(table);
        AddTelluriumElectronData(table);
        AddIodineElectronData(table);
        AddXenonElectronData(table);
        AddCesiumElectronData(table);
        AddBariumElectronData(table);
        AddLanthanumElectronData(table);
        AddCeriumElectronData(table);
        AddPraseodymiumElectronData(table);
        AddNeodymiumElectronData(table);
        AddPromethiumElectronData(table);
        AddSamariumElectronData(table);
        AddEuropiumElectronData(table);
        AddGadoliniumElectronData(table);
        AddTerbiumElectronData(table);
        AddDysprosiumElectronData(table);
        AddHolmiumElectronData(table);
        AddErbiumElectronData(table);
        AddThuliumElectronData(table);
        AddYtterbiumElectronData(table);
        AddLutetiumElectronData(table);
        AddHafniumElectronData(table);
        AddTantalumElectronData(table);
        AddTungstenElectronData(table);
        AddRheniumElectronData(table);
        AddOsmiumElectronData(table);
        AddIridiumElectronData(table);
        AddPlatinumElectronData(table);
        AddGoldElectronData(table);
        AddMercuryElectronData(table);
        AddThalliumElectronData(table);
        AddLeadElectronData(table);
        AddBismuthElectronData(table);
        AddPoloniumElectronData(table);
        AddAstatineElectronData(table);
        AddRadonElectronData(table);
        AddFranciumElectronData(table);
        AddRadiumElectronData(table);
        AddActiniumElectronData(table);
        AddThoriumElectronData(table);
        AddProtactiniumElectronData(table);
        AddUraniumElectronData(table);
        AddNeptuniumElectronData(table);
        AddPlutoniumElectronData(table);
        AddAmericiumElectronData(table);
        AddCuriumElectronData(table);
        AddBerkeliumElectronData(table);
        AddCaliforniumElectronData(table);
        AddEinsteiniumElectronData(table);
        AddFermiumElectronData(table);
        AddMendeleviumElectronData(table);
        AddNobeliumElectronData(table);
        AddLawrenciumElectronData(table);
        AddRutherfordiumElectronData(table);
        AddDubniumElectronData(table);
        AddSeaborgiumElectronData(table);
        AddBohriumElectronData(table);
        AddHassiumElectronData(table);
        AddMeitneriumElectronData(table);
        AddDarmstadtiumElectronData(table);
        AddRoentgeniumElectronData(table);
        AddCoperniciumElectronData(table);
        AddNihoniumElectronData(table);
        AddFleroviumElectronData(table);
        AddMoscoviumElectronData(table);
        AddLivermoriumElectronData(table);
        AddTennessineElectronData(table);
        AddOganessonElectronData(table);
    }

    private static void AddHydrogenElectronData(PeriodicTable table)
    {
        Element element = table.Search("H");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s¹", "1s¹",
            1, 1.0);        
    }

    private static void AddHeliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("He");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s²", "[He]",
            2, 1.70);        
    }

    private static void AddLithiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Li");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s¹", "[He] 2s¹",
            1, 1.30);
    }

    private static void AddBerylliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Be");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s²", "[He] 2s²",
            2, 1.95);
    }

    private static void AddBoronElectronData(PeriodicTable table)
    {
        Element element = table.Search("B");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p¹", "[He] 2s² 2p¹",
            3, 2.60);
    }

    private static void AddCarbonElectronData(PeriodicTable table)
    {
        Element element = table.Search("C");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p²", "[He] 2s² 2p²",
            4, 3.25);
    }

    private static void AddNitrogenElectronData(PeriodicTable table)
    {
        Element element = table.Search("N");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p³", "[He] 2s² 2p³",
            5, 4.05);
    }

    private static void AddOxygenElectronData(PeriodicTable table)
    {
        Element element = table.Search("O");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁴", "[He] 2s² 2p⁴",
            6, 4.55);
    }

    private static void AddFluorineElectronData(PeriodicTable table)
    {
        Element element = table.Search("F");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁵", "[He] 2s² 2p⁵",
            7, 5.20);
    }

    private static void AddNeonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ne");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶", "[He] 2s² 2p⁶",
            8, 5.85);
    }

    private static void AddSodiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Na");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s¹", "[Ne] 3s¹",
            1, 2.20);
    }

    private static void AddMagnesiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Mg");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s²", "[Ne] 3s²",
            2, 2.85);
    }

    private static void AddAluminumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Al");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p¹", "[Ne] 3s² 3p¹",
            3, 3.50);
    }

    private static void AddSiliconElectronData(PeriodicTable table)
    {
        Element element = table.Search("Si");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p²", "[Ne] 3s² 3p²",
            4, 4.15);
    }

    private static void AddPhosphorusElectronData(PeriodicTable table)
    {
        Element element = table.Search("P");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p³", "[Ne] 3s² 3p³",
            5, 4.80);
    }

    private static void AddSulfurElectronData(PeriodicTable table)
    {
        Element element = table.Search("S");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁴", "[Ne] 3s² 3p⁴",
            6, 5.45);
    }

    private static void AddChlorineElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cl");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁵", "[Ne] 3s² 3p⁵",
            7, 6.10);
    }

    private static void AddArgonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ar");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶", "[Ne] 3s² 3p⁶",
            8, 6.75);
    }

    private static void AddPotassiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("K");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s¹", "[Ar] 4s¹",
            1, 2.20);
    }

    private static void AddCalciumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ca");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s²", "[Ar] 4s²",
            2, 2.85);
    }

    private static void AddScandiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sc");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹ 4s²", "[Ar] 3d¹ 4s²",
            2, 2.85);
    }

    private static void AddTitaniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ti");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d² 4s²", "[Ar] 3d² 4s²",
            2, 2.85);
    }

    private static void AddVanadiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("V");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d³ 4s²", "[Ar] 3d³ 4s²",
            2, 2.85);
    }

    private static void AddChromiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d⁵ 4s¹", "[Ar] 3d⁵ 4s¹",
            1, 2.20);
    }

    private static void AddManganeseElectronData(PeriodicTable table)
    {
        Element element = table.Search("Mn");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d⁵ 4s²", "[Ar] 3d⁵ 4s²",
            2, 2.85);
    }

    private static void AddIronElectronData(PeriodicTable table)
    {
        Element element = table.Search("Fe");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d⁶ 4s²", "[Ar] 3d⁶ 4s²",
            2, 2.85);
    }

    private static void AddCobaltElectronData(PeriodicTable table)
    {
        Element element = table.Search("Co");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d⁷ 4s²", "[Ar] 3d⁷ 4s²",
            2, 2.85);
    }

    private static void AddNickelElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ni");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d⁸ 4s²", "[Ar] 3d⁸ 4s²",
            2, 2.85);
    }

    private static void AddCopperElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cu");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s¹", "[Ar] 3d¹⁰ 4s¹",
            1, 2.20);
    }

    private static void AddZincElectronData(PeriodicTable table)
    {
        Element element = table.Search("Zn");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s²", "[Ar] 3d¹⁰ 4s²",
            2, 2.85);
    }

    private static void AddGalliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ga");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p¹", "[Ar] 3d¹⁰ 4s² 4p¹",
            3, 3.20);
    }

    private static void AddGermaniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ge");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p²", "[Ar] 3d¹⁰ 4s² 4p²",
            4, 3.85);
    }

    private static void AddArsenicElectronData(PeriodicTable table)
    {
        Element element = table.Search("As");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p³", "[Ar] 3d¹⁰ 4s² 4p³",
            5, 4.50);
    }

    private static void AddSeleniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Se");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁴", "[Ar] 3d¹⁰ 4s² 4p⁴",
            6, 5.15);
    }

    private static void AddBromineElectronData(PeriodicTable table)
    {
        Element element = table.Search("Br");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁵", "[Ar] 3d¹⁰ 4s² 4p⁵",
            7, 5.80);
    }

    private static void AddKryptonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Kr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶", "[Ar] 3d¹⁰ 4s² 4p⁶",
            8, 6.45);
    }

    private static void AddRubidiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Rb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 5s¹", "[Kr] 5s¹",
            1, 2.10);
    }

    private static void AddStrontiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 5s²", "[Kr] 5s²",
            2, 2.75);
    }

    private static void AddYttriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Y");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹ 5s²", "[Kr] 4d¹ 5s²",
            2, 2.75);
    }

    private static void AddZirconiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Zr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d² 5s²", "[Kr] 4d² 5s²",
            2, 2.75);
    }

    private static void AddNiobiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Nb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d⁴ 5s¹", "[Kr] 4d⁴ 5s¹",
            1, 2.10);
    }

    private static void AddMolybdenumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Mo");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d⁵ 5s¹", "[Kr] 4d⁵ 5s¹",
            1, 2.10);
    }

    private static void AddTechnetiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Tc");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d⁵ 5s²", "[Kr] 4d⁵ 5s²",
            2, 2.75);
    }

    private static void AddRutheniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ru");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d⁷ 5s¹", "[Kr] 4d⁷ 5s¹",
            1, 2.10);
    }

    private static void AddRhodiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Rh");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d⁸ 5s¹", "[Kr] 4d⁸ 5s¹",
            1, 2.10);
    }

    private static void AddPalladiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pd");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰", "[Kr] 4d¹⁰",
            0, 0.00);
    }

    private static void AddSilverElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ag");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s¹", "[Kr] 4d¹⁰ 5s¹",
            1, 2.10);
    }

    private static void AddCadmiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cd");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s²", "[Kr] 4d¹⁰ 5s²",
            2, 2.75);
    }

    private static void AddIndiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("In");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p¹", "[Kr] 4d¹⁰ 5s² 5p¹",
            3, 3.20);
    }

    private static void AddTinElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sn");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p²", "[Kr] 4d¹⁰ 5s² 5p²",
            4, 3.85);
    }

    private static void AddAntimonyElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p³", "[Kr] 4d¹⁰ 5s² 5p³",
            5, 4.50);
    }

    private static void AddTelluriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Te");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p⁴", "[Kr] 4d¹⁰ 5s² 5p⁴",
            6, 5.15);
    }

    private static void AddIodineElectronData(PeriodicTable table)
    {
        Element element = table.Search("I");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p⁵", "[Kr] 4d¹⁰ 5s² 5p⁵",
            7, 5.80);
    }

    private static void AddXenonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Xe");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 3d¹⁰ 4s² 4p⁶ 4d¹⁰ 5s² 5p⁶", "[Kr] 4d¹⁰ 5s² 5p⁶",
            8, 6.45);
    }

    private static void AddCesiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cs");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 6s¹", "[Xe] 6s¹",
            1, 2.00);
    }

    private static void AddBariumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ba");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 6s²", "[Xe] 6s²",
            2, 2.65);
    }

    private static void AddLanthanumElectronData(PeriodicTable table)
    {
        Element element = table.Search("La");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 5d¹ 6s²",
            "[Xe] 5d¹ 6s²",
            2, 2.65);
    }

    private static void AddCeriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ce");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹ 5d¹ 6s²",
            "[Xe] 4f¹ 5d¹ 6s²",
            2, 2.65);
    }

    private static void AddPraseodymiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f³ 6s²",
            "[Xe] 4f³ 6s²",
            2, 2.65);
    }

    private static void AddNeodymiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Nd");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁴ 6s²",
            "[Xe] 4f⁴ 6s²",
            2, 2.65);
    }

    private static void AddPromethiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pm");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁵ 6s²",
            "[Xe] 4f⁵ 6s²",
            2, 2.65);
    }

    private static void AddSamariumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sm");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁶ 6s²",
            "[Xe] 4f⁶ 6s²",
            2, 2.65);
    }

    private static void AddEuropiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Eu");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁷ 6s²",
            "[Xe] 4f⁷ 6s²",
            2, 2.65);
    }

    private static void AddGadoliniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Gd");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁷ 5d¹ 6s²",
            "[Xe] 4f⁷ 5d¹ 6s²",
            2, 2.65);
    }

    private static void AddTerbiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Tb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f⁹ 6s²",
            "[Xe] 4f⁹ 6s²",
            2, 2.65);
    }

    private static void AddDysprosiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Dy");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁰ 6s²",
            "[Xe] 4f¹⁰ 6s²",
            2, 2.65);
    }

    private static void AddHolmiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ho");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹¹ 6s²",
            "[Xe] 4f¹¹ 6s²",
            2, 2.65);
    }

    private static void AddErbiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Er");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹² 6s²",
            "[Xe] 4f¹² 6s²",
            2, 2.65);
    }

    private static void AddThuliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Tm");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹³ 6s²",
            "[Xe] 4f¹³ 6s²",
            2, 2.65);
    }

    private static void AddYtterbiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Yb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 6s²",
            "[Xe] 4f¹⁴ 6s²",
            2, 2.65);
    }

    private static void AddLutetiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Lu");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹ 6s²",
            "[Xe] 4f¹⁴ 5d¹ 6s²",
            2, 2.65);
    }

    private static void AddHafniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Hf");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d² 6s²",
            "[Xe] 4f¹⁴ 5d² 6s²",
            2, 2.65);
    }

    private static void AddTantalumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ta");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d³ 6s²",
            "[Xe] 4f¹⁴ 5d³ 6s²",
            2, 2.65);
    }

    private static void AddTungstenElectronData(PeriodicTable table)
    {
        Element element = table.Search("W");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d⁴ 6s²",
            "[Xe] 4f¹⁴ 5d⁴ 6s²",
            2, 2.65);
    }

    private static void AddRheniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Re");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d⁵ 6s²",
            "[Xe] 4f¹⁴ 5d⁵ 6s²",
            2, 2.65);
    }

    private static void AddOsmiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Os");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d⁶ 6s²",
            "[Xe] 4f¹⁴ 5d⁶ 6s²",
            2, 2.65);
    }

    private static void AddIridiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ir");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d⁷ 6s²",
            "[Xe] 4f¹⁴ 5d⁷ 6s²",
            2, 2.65);
    }

    private static void AddPlatinumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pt");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d⁹ 6s¹",
            "[Xe] 4f¹⁴ 5d⁹ 6s¹",
            1, 2.00);
    }

    private static void AddGoldElectronData(PeriodicTable table)
    {
        Element element = table.Search("Au");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s¹",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s¹",
            1, 2.00);
    }

    private static void AddMercuryElectronData(PeriodicTable table)
    {
        Element element = table.Search("Hg");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s²",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s²",
            2, 2.65);
    }

    private static void AddThalliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Tl");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p¹",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p¹",
            3, 3.20);
    }

    private static void AddLeadElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pb");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p²",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p²",
            4, 3.85);
    }

    private static void AddBismuthElectronData(PeriodicTable table)
    {
        Element element = table.Search("Bi");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p³",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p³",
            5, 4.50);
    }

    private static void AddPoloniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Po");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁴",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁴",
            6, 5.15);
    }

    private static void AddAstatineElectronData(PeriodicTable table)
    {
        Element element = table.Search("At");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁵",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁵",
            7, 5.80);
    }

    private static void AddRadonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Rn");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶",
            "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁶",
            8, 6.45);
    }

    private static void AddFranciumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Fr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 7s¹",
            "[Rn] 7s¹",
            1, 2.00);
    }

    private static void AddRadiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ra");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 7s²",
            "[Rn] 7s²",
            2, 2.65);
    }

    private static void AddActiniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ac");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 6d¹ 7s²",
            "[Rn] 6d¹ 7s²",
            2, 2.65);
    }

    private static void AddThoriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Th");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 6d² 7s²",
            "[Rn] 6d² 7s²",
            2, 2.65);
    }

    private static void AddProtactiniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pa");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f² 6d¹ 7s²",
            "[Rn] 5f² 6d¹ 7s²",
            2, 2.65);
    }

    private static void AddUraniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("U");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f³ 6d¹ 7s²",
            "[Rn] 5f³ 6d¹ 7s²",
            2, 2.65);
    }

    private static void AddNeptuniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Np");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f⁴ 6d¹ 7s²",
            "[Rn] 5f⁴ 6d¹ 7s²",
            2, 2.65);
    }

    private static void AddPlutoniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Pu");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f⁶ 7s²",
            "[Rn] 5f⁶ 7s²",
            2, 2.65);
    }

    private static void AddAmericiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Am");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f⁷ 7s²",
            "[Rn] 5f⁷ 7s²",
            2, 2.65);
    }

    private static void AddCuriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cm");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f⁷ 6d¹ 7s²",
            "[Rn] 5f⁷ 6d¹ 7s²",
            2, 2.65);
    }

    private static void AddBerkeliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Bk");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f⁹ 7s²",
            "[Rn] 5f⁹ 7s²",
            2, 2.65);
    }

    private static void AddCaliforniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cf");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁰ 7s²",
            "[Rn] 5f¹⁰ 7s²",
            2, 2.65);
    }

    private static void AddEinsteiniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Es");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹¹ 7s²",
            "[Rn] 5f¹¹ 7s²",
            2, 2.65);
    }

    private static void AddFermiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Fm");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹² 7s²",
            "[Rn] 5f¹² 7s²",
            2, 2.65);
    }

    private static void AddMendeleviumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Md");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹³ 7s²",
            "[Rn] 5f¹³ 7s²",
            2, 2.65);
    }

    private static void AddNobeliumElectronData(PeriodicTable table)
    {
        Element element = table.Search("No");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 7s²",
            "[Rn] 5f¹⁴ 7s²",
            2, 2.65);
    }

    private static void AddLawrenciumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Lr");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 7s² 7p¹",
            "[Rn] 5f¹⁴ 7s² 7p¹",
            1, 2.00);
    }

    private static void AddRutherfordiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Rf");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d² 7s²",
            "[Rn] 5f¹⁴ 6d² 7s²",
            2, 2.65);
    }

    private static void AddDubniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Db");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d³ 7s²",
            "[Rn] 5f¹⁴ 6d³ 7s²",
            2, 2.65);
    }

    private static void AddSeaborgiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Sg");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁴ 7s²",
            "[Rn] 5f¹⁴ 6d⁴ 7s²",
            2, 2.65);
    }

    private static void AddBohriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Bh");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁵ 7s²",
            "[Rn] 5f¹⁴ 6d⁵ 7s²",
            2, 2.65);
    }

    private static void AddHassiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Hs");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁶ 7s²",
            "[Rn] 5f¹⁴ 6d⁶ 7s²",
            2, 2.65);
    }

    private static void AddMeitneriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Mt");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁷ 7s²",
            "[Rn] 5f¹⁴ 6d⁷ 7s²",
            2, 2.65);
    }

    private static void AddDarmstadtiumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ds");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁸ 7s²",
            "[Rn] 5f¹⁴ 6d⁸ 7s²",
            2, 2.65);
    }

    private static void AddRoentgeniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Rg");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d⁹ 7s²",
            "[Rn] 5f¹⁴ 6d⁹ 7s²",
            2, 2.65);
    }

    private static void AddCoperniciumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Cn");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s²",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s²",
            2, 2.65);
    }

    private static void AddNihoniumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Nh");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p¹",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p¹",
            3, 3.20);
    }

    private static void AddFleroviumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Fl");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p²",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p²",
            4, 3.85);
    }

    private static void AddMoscoviumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Mc");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p³",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p³",
            5, 4.50);
    }

    private static void AddLivermoriumElectronData(PeriodicTable table)
    {
        Element element = table.Search("Lv");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p⁴",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁴",
            6, 5.15);
    }

    private static void AddTennessineElectronData(PeriodicTable table)
    {
        Element element = table.Search("Ts");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p⁵",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁵",
            7, 5.80);
    }

    private static void AddOganessonElectronData(PeriodicTable table)
    {
        Element element = table.Search("Og");
        element.ElectronConfiguration = new ElectronConfiguration(
            "1s² 2s² 2p⁶ 3s² 3p⁶ 4s² 3d¹⁰ 4p⁶ 5s² 4d¹⁰ 5p⁶ 4f¹⁴ 5d¹⁰ 6s² 6p⁶ 5f¹⁴ 6d¹⁰ 7s² 7p⁶",
            "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁶",
            8, 6.45);
    }
}
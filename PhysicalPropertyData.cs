public static class PhysicalPropertyData
{
    public static void AddPhysicalPropertyData(PeriodicTable table)
    {
        AddHydrogenPhysicalPropertyData(table);
        AddHeliumPhysicalPropertyData(table);
        AddLithiumPhysicalPropertyData(table);
        AddBerylliumPhysicalPropertyData(table);
        AddBoronPhysicalPropertyData(table);
        AddCarbonPhysicalPropertyData(table);
        AddNitrogenPhysicalPropertyData(table);
        AddOxygenPhysicalPropertyData(table);
        AddFluorinePhysicalPropertyData(table);
        AddNeonPhysicalPropertyData(table);
        AddSodiumPhysicalPropertyData(table);
        AddMagnesiumPhysicalPropertyData(table);
        AddAluminumPhysicalPropertyData(table);
        AddSiliconPhysicalPropertyData(table);
        AddPhosphorusPhysicalPropertyData(table);
        AddSulfurPhysicalPropertyData(table);
        AddChlorinePhysicalPropertyData(table);
        AddArgonPhysicalPropertyData(table);
        AddPotassiumPhysicalPropertyData(table);
        AddCalciumPhysicalPropertyData(table);
        AddScandiumPhysicalPropertyData(table);
        AddTitaniumPhysicalPropertyData(table);
        AddVanadiumPhysicalPropertyData(table);
        AddChromiumPhysicalPropertyData(table);
        AddManganesePhysicalPropertyData(table);
        AddIronPhysicalPropertyData(table);
        AddCobaltPhysicalPropertyData(table);
        AddNickelPhysicalPropertyData(table);
        AddCopperPhysicalPropertyData(table);
        AddZincPhysicalPropertyData(table);
        AddGalliumPhysicalPropertyData(table);
        AddGermaniumPhysicalPropertyData(table);
        AddArsenicPhysicalPropertyData(table);
        AddSeleniumPhysicalPropertyData(table);
        AddBrominePhysicalPropertyData(table);
        AddKryptonPhysicalPropertyData(table);
        AddRubidiumPhysicalPropertyData(table);
        AddStrontiumPhysicalPropertyData(table);
        AddYttriumPhysicalPropertyData(table);
        AddZirconiumPhysicalPropertyData(table);
        AddNiobiumPhysicalPropertyData(table);
        AddMolybdenumPhysicalPropertyData(table);
        AddTechnetiumPhysicalPropertyData(table);
        AddRutheniumPhysicalPropertyData(table);
        AddRhodiumPhysicalPropertyData(table);
        AddPalladiumPhysicalPropertyData(table);
        AddSilverPhysicalPropertyData(table);
        AddCadmiumPhysicalPropertyData(table);
        AddIndiumPhysicalPropertyData(table);
        AddTinPhysicalPropertyData(table);
        AddAntimonyPhysicalPropertyData(table);
        AddTelluriumPhysicalPropertyData(table);
        AddIodinePhysicalPropertyData(table);
        AddXenonPhysicalPropertyData(table);
        AddCesiumPhysicalPropertyData(table);
        AddBariumPhysicalPropertyData(table);
        AddLanthanumPhysicalPropertyData(table);
        AddCeriumPhysicalPropertyData(table);
        AddPraseodymiumPhysicalPropertyData(table);
        AddNeodymiumPhysicalPropertyData(table);
        AddPromethiumPhysicalPropertyData(table);
        AddSamariumPhysicalPropertyData(table);
        AddEuropiumPhysicalPropertyData(table);
        AddGadoliniumPhysicalPropertyData(table);
        AddTerbiumPhysicalPropertyData(table);
        AddDysprosiumPhysicalPropertyData(table);
        AddHolmiumPhysicalPropertyData(table);
        AddErbiumPhysicalPropertyData(table);
        AddThuliumPhysicalPropertyData(table);
        AddYtterbiumPhysicalPropertyData(table);
        AddLutetiumPhysicalPropertyData(table);
        AddHafniumPhysicalPropertyData(table);
        AddTantalumPhysicalPropertyData(table);
        AddTungstenPhysicalPropertyData(table);
        AddRheniumPhysicalPropertyData(table);
        AddOsmiumPhysicalPropertyData(table);
        AddIridiumPhysicalPropertyData(table);
        AddPlatinumPhysicalPropertyData(table);
        AddGoldPhysicalPropertyData(table);
        AddMercuryPhysicalPropertyData(table);
        AddThalliumPhysicalPropertyData(table);
        AddLeadPhysicalPropertyData(table);
        AddBismuthPhysicalPropertyData(table);
        AddPoloniumPhysicalPropertyData(table);
        AddAstatinePhysicalPropertyData(table);
        AddRadonPhysicalPropertyData(table);
        AddFranciumPhysicalPropertyData(table);
        AddRadiumPhysicalPropertyData(table);
        AddActiniumPhysicalPropertyData(table);
        AddThoriumPhysicalPropertyData(table);
        AddProtactiniumPhysicalPropertyData(table);
        AddUraniumPhysicalPropertyData(table);
        AddNeptuniumPhysicalPropertyData(table);
        AddPlutoniumPhysicalPropertyData(table);
        AddAmericiumPhysicalPropertyData(table);
        AddCuriumPhysicalPropertyData(table);
        AddBerkeliumPhysicalPropertyData(table);
        AddCaliforniumPhysicalPropertyData(table);
        AddEinsteiniumPhysicalPropertyData(table);
        AddFermiumPhysicalPropertyData(table);
        AddMendeleviumPhysicalPropertyData(table);
        AddNobeliumPhysicalPropertyData(table);
        AddLawrenciumPhysicalPropertyData(table);
        AddRutherfordiumPhysicalPropertyData(table);
        AddDubniumPhysicalPropertyData(table);
        AddSeaborgiumPhysicalPropertyData(table);
        AddBohriumPhysicalPropertyData(table);
        AddHassiumPhysicalPropertyData(table);
        AddMeitneriumPhysicalPropertyData(table);
        AddDarmstadtiumPhysicalPropertyData(table);
        AddRoentgeniumPhysicalPropertyData(table);
        AddCoperniciumPhysicalPropertyData(table);
        AddNihoniumPhysicalPropertyData(table);
        AddFleroviumPhysicalPropertyData(table);
        AddMoscoviumPhysicalPropertyData(table);
        AddLivermoriumPhysicalPropertyData(table);
        AddTennessinePhysicalPropertyData(table);
        AddOganessonPhysicalPropertyData(table);
    }

    private static void AddHydrogenPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("H");
        element.PhysicalProperties = new PhysicalProperties(53, 2.20, 72.8, 20.28, 13.99);  
    }

    private static void AddHeliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("He");
        element.PhysicalProperties = new PhysicalProperties(31, 0.00, 0.0, 4.22, 0.95);  
    }

    private static void AddLithiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Li");
        element.PhysicalProperties = new PhysicalProperties(167, 0.98, 59.6, 1603, 453.69);    
    }
    private static void AddNitrogenPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("N");
        element.PhysicalProperties = new PhysicalProperties(56, 3.04, 0.0, 77.36, 63.15);    
    }

    private static void AddOxygenPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("O");
        element.PhysicalProperties = new PhysicalProperties(48, 3.44, 141.0, 90.20, 54.36);    
    }

    private static void AddFluorinePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("F");
        element.PhysicalProperties = new PhysicalProperties(42, 3.98, 328.0, 85.03, 53.53);    
    }

    private static void AddNeonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ne");
        element.PhysicalProperties = new PhysicalProperties(38, 0.00, 0.0, 27.07, 24.56);    
    }

    private static void AddSodiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Na");
        element.PhysicalProperties = new PhysicalProperties(190, 0.93, 52.8, 1156, 370.87);    
    }

    private static void AddMagnesiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mg");
        element.PhysicalProperties = new PhysicalProperties(145, 1.31, 0.0, 1363, 923);    
    }

    private static void AddAluminumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Al");
        element.PhysicalProperties = new PhysicalProperties(118, 1.61, 42.5, 2792, 933.47);    
    }

    private static void AddSiliconPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Si");
        element.PhysicalProperties = new PhysicalProperties(111, 1.90, 133.6, 3538, 1687);    
    }

    private static void AddPhosphorusPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("P");
        element.PhysicalProperties = new PhysicalProperties(98, 2.19, 72.0, 553.7, 317.3);    
    }

    private static void AddSulfurPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("S");
        element.PhysicalProperties = new PhysicalProperties(88, 2.58, 200.4, 717.8, 388.36);    
    }

    private static void AddChlorinePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cl");
        element.PhysicalProperties = new PhysicalProperties(79, 3.16, 349.0, 239.11, 171.6);    
    }

    private static void AddArgonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ar");
        element.PhysicalProperties = new PhysicalProperties(71, 0.00, 0.0, 87.30, 83.81);    
    }

    private static void AddPotassiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("K");
        element.PhysicalProperties = new PhysicalProperties(243, 0.82, 48.4, 1032, 336.53);    
    }

    private static void AddCalciumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ca");
        element.PhysicalProperties = new PhysicalProperties(194, 1.00, 2.4, 1757, 1115);    
    }

    private static void AddScandiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sc");
        element.PhysicalProperties = new PhysicalProperties(184, 1.36, 18.1, 3109, 1814);    
    }

    private static void AddTitaniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ti");
        element.PhysicalProperties = new PhysicalProperties(176, 1.54, 7.6, 3560, 1941);    
    }
    private static void AddBerylliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Be");
        element.PhysicalProperties = new PhysicalProperties(112, 1.57, 0.0, 2742, 1560);    
    }

    private static void AddBoronPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("B");
        element.PhysicalProperties = new PhysicalProperties(87, 2.04, 26.7, 4200, 2349);    
    }

    private static void AddCarbonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("C");
        element.PhysicalProperties = new PhysicalProperties(67, 2.55, 121.8, 4300, 3823);    
    }

    private static void AddVanadiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("V");
        element.PhysicalProperties = new PhysicalProperties(171, 1.63, 50.6, 3680, 2183);
    }

    private static void AddChromiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cr");
        element.PhysicalProperties = new PhysicalProperties(166, 1.66, 64.3, 2944, 2180);
    }

    private static void AddManganesePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mn");
        element.PhysicalProperties = new PhysicalProperties(161, 1.55, 0.0, 2334, 1519);
    }

    private static void AddIronPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fe");
        element.PhysicalProperties = new PhysicalProperties(156, 1.83, 15.7, 3134, 1811);
    }

    private static void AddCobaltPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Co");
        element.PhysicalProperties = new PhysicalProperties(152, 1.88, 63.7, 3200, 1768);
    }

    private static void AddNickelPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ni");
        element.PhysicalProperties = new PhysicalProperties(149, 1.91, 111.6, 3186, 1728);
    }

    private static void AddCopperPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cu");
        element.PhysicalProperties = new PhysicalProperties(145, 1.90, 118.4, 2835, 1357.77);
    }

    private static void AddZincPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Zn");
        element.PhysicalProperties = new PhysicalProperties(142, 1.65, 0.0, 1180, 692.68);
    }

    private static void AddGalliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ga");
        element.PhysicalProperties = new PhysicalProperties(136, 1.81, 28.9, 2673, 302.91);
    }

    private static void AddGermaniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ge");
        element.PhysicalProperties = new PhysicalProperties(125, 2.01, 119.0, 3106, 1211.4);
    }

    private static void AddArsenicPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("As");
        element.PhysicalProperties = new PhysicalProperties(114, 2.18, 78.0, 887, 1090);
    }

    private static void AddSeleniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Se");
        element.PhysicalProperties = new PhysicalProperties(103, 2.55, 195.0, 958, 494);
    }

    private static void AddBrominePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Br");
        element.PhysicalProperties = new PhysicalProperties(94, 2.96, 324.6, 332.0, 265.8);
    }

    private static void AddKryptonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Kr");
        element.PhysicalProperties = new PhysicalProperties(88, 3.00, 0.0, 119.93, 115.79);
    }

    private static void AddRubidiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rb");
        element.PhysicalProperties = new PhysicalProperties(265, 0.82, 46.9, 961, 312.46);
    }

    private static void AddStrontiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sr");
        element.PhysicalProperties = new PhysicalProperties(219, 0.95, 5.0, 1655, 1050);
    }

    private static void AddYttriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Y");
        element.PhysicalProperties = new PhysicalProperties(212, 1.22, 29.6, 3609, 1799);
    }

    private static void AddZirconiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Zr");
        element.PhysicalProperties = new PhysicalProperties(206, 1.33, 41.1, 4682, 2128);
    }

    private static void AddNiobiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nb");
        element.PhysicalProperties = new PhysicalProperties(198, 1.60, 88.5, 5017, 2750);
    }

    private static void AddMolybdenumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mo");
        element.PhysicalProperties = new PhysicalProperties(190, 2.16, 72.3, 4912, 2896);
    }

    private static void AddTechnetiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tc");
        element.PhysicalProperties = new PhysicalProperties(183, 1.90, 53.0, 4538, 2430);
    }

    private static void AddRutheniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ru");
        element.PhysicalProperties = new PhysicalProperties(178, 2.20, 101.3, 4423, 2607);
    }

    private static void AddRhodiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rh");
        element.PhysicalProperties = new PhysicalProperties(173, 2.28, 109.7, 3968, 2237);
    }

    private static void AddPalladiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pd");
        element.PhysicalProperties = new PhysicalProperties(169, 2.20, 54.2, 3236, 1828.05);
    }

    private static void AddSilverPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ag");
        element.PhysicalProperties = new PhysicalProperties(165, 1.93, 125.6, 2435, 1234.93);
    }

    private static void AddCadmiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cd");
        element.PhysicalProperties = new PhysicalProperties(161, 1.69, 0.0, 1040, 594.22);
    }

    private static void AddIndiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("In");
        element.PhysicalProperties = new PhysicalProperties(156, 1.78, 28.9, 2345, 429.75);
    }

    private static void AddTinPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sn");
        element.PhysicalProperties = new PhysicalProperties(145, 1.96, 107.3, 2875, 505.08);
    }

    private static void AddAntimonyPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sb");
        element.PhysicalProperties = new PhysicalProperties(133, 2.05, 103.2, 1908, 903.78);
    }

    private static void AddTelluriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Te");
        element.PhysicalProperties = new PhysicalProperties(123, 2.10, 190.2, 1261, 722.66);
    }

    private static void AddIodinePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("I");
        element.PhysicalProperties = new PhysicalProperties(115, 2.66, 295.2, 457.4, 386.85);
    }

    private static void AddXenonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Xe");
        element.PhysicalProperties = new PhysicalProperties(108, 2.60, 0.0, 165.03, 161.40);
    }

    private static void AddCesiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cs");
        element.PhysicalProperties = new PhysicalProperties(298, 0.79, 45.5, 944, 301.59);
    }

    private static void AddBariumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ba");
        element.PhysicalProperties = new PhysicalProperties(253, 0.89, 13.9, 2170, 1000);
    }

    private static void AddLanthanumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("La");
        element.PhysicalProperties = new PhysicalProperties(195, 1.10, 48.0, 3737, 1193);
    }

    private static void AddCeriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ce");
        element.PhysicalProperties = new PhysicalProperties(185, 1.12, 50.0, 3716, 1068);
    }

    private static void AddPraseodymiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pr");
        element.PhysicalProperties = new PhysicalProperties(247, 1.13, 50.0, 3793, 1208);
    }

    private static void AddNeodymiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nd");
        element.PhysicalProperties = new PhysicalProperties(206, 1.14, 50.0, 3347, 1297);
    }

    private static void AddPromethiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pm");
        element.PhysicalProperties = new PhysicalProperties(205, 1.13, 50.0, 3273, 1315);
    }

    private static void AddSamariumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sm");
        element.PhysicalProperties = new PhysicalProperties(238, 1.17, 50.0, 2067, 1345);
    }

    private static void AddEuropiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Eu");
        element.PhysicalProperties = new PhysicalProperties(231, 1.20, 50.0, 1802, 1099);
    }

    private static void AddGadoliniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Gd");
        element.PhysicalProperties = new PhysicalProperties(233, 1.20, 50.0, 3546, 1585);
    }

    private static void AddTerbiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tb");
        element.PhysicalProperties = new PhysicalProperties(225, 1.10, 50.0, 3503, 1629);
    }

    private static void AddDysprosiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Dy");
        element.PhysicalProperties = new PhysicalProperties(228, 1.22, 50.0, 2840, 1680);
    }

    private static void AddHolmiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ho");
        element.PhysicalProperties = new PhysicalProperties(226, 1.23, 50.0, 2993, 1734);
    }

    private static void AddErbiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Er");
        element.PhysicalProperties = new PhysicalProperties(226, 1.24, 50.0, 3141, 1802);
    }

    private static void AddThuliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tm");
        element.PhysicalProperties = new PhysicalProperties(222, 1.25, 50.0, 2223, 1818);
    }

    private static void AddYtterbiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Yb");
        element.PhysicalProperties = new PhysicalProperties(222, 1.10, 50.0, 1469, 1097);
    }

    private static void AddLutetiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lu");
        element.PhysicalProperties = new PhysicalProperties(217, 1.27, 33.4, 3675, 1936);
    }

    private static void AddHafniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hf");
        element.PhysicalProperties = new PhysicalProperties(208, 1.30, 0.0, 4876, 2506);
    }

    private static void AddTantalumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ta");
        element.PhysicalProperties = new PhysicalProperties(200, 1.50, 31.0, 5731, 3290);
    }

    private static void AddTungstenPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("W");
        element.PhysicalProperties = new PhysicalProperties(193, 2.36, 78.6, 6203, 3695);
    }

    private static void AddRheniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Re");
        element.PhysicalProperties = new PhysicalProperties(188, 1.90, 14.5, 5869, 3459);
    }

    private static void AddOsmiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Os");
        element.PhysicalProperties = new PhysicalProperties(185, 2.20, 106.1, 5285, 3306);
    }

    private static void AddIridiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ir");
        element.PhysicalProperties = new PhysicalProperties(180, 2.20, 151.0, 4701, 2739);
    }

    private static void AddPlatinumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pt");
        element.PhysicalProperties = new PhysicalProperties(177, 2.28, 205.3, 4098, 2041.4);
    }

    private static void AddGoldPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Au");
        element.PhysicalProperties = new PhysicalProperties(174, 2.54, 222.8, 3129, 1337.33);
    }

    private static void AddMercuryPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hg");
        element.PhysicalProperties = new PhysicalProperties(171, 2.00, 0.0, 629.88, 234.32);
    }

    private static void AddThalliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Tl");
        element.PhysicalProperties = new PhysicalProperties(156, 1.62, 19.2, 1746, 577);
    }

    private static void AddLeadPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pb");
        element.PhysicalProperties = new PhysicalProperties(154, 2.33, 35.1, 2022, 600.61);
    }

    private static void AddBismuthPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bi");
        element.PhysicalProperties = new PhysicalProperties(143, 2.02, 91.2, 1837, 544.7);
    }

    private static void AddPoloniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Po");
        element.PhysicalProperties = new PhysicalProperties(135, 2.00, 183.3, 1235, 527);
    }

    private static void AddAstatinePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("At");
        element.PhysicalProperties = new PhysicalProperties(127, 2.20, 270.1, 610, 575);
    }

    private static void AddRadonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rn");
        element.PhysicalProperties = new PhysicalProperties(120, 0.00, 0.0, 211.5, 202.0);
    }

    private static void AddFranciumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fr");
        element.PhysicalProperties = new PhysicalProperties(348, 0.70, 47.0, 950, 300);
    }

    private static void AddRadiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ra");
        element.PhysicalProperties = new PhysicalProperties(283, 0.90, 9.6, 2010, 973);
    }

    private static void AddActiniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ac");
        element.PhysicalProperties = new PhysicalProperties(195, 1.10, 33.8, 3471, 1323);
    }

    private static void AddThoriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Th");
        element.PhysicalProperties = new PhysicalProperties(180, 1.30, 112.7, 5061, 2023);
    }

    private static void AddProtactiniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pa");
        element.PhysicalProperties = new PhysicalProperties(180, 1.50, 53.0, 4300, 1841);
    }

    private static void AddUraniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("U");
        element.PhysicalProperties = new PhysicalProperties(175, 1.38, 50.0, 4404, 1405.3);
    }

    private static void AddNeptuniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Np");
        element.PhysicalProperties = new PhysicalProperties(175, 1.36, 45.0, 4447, 917);
    }

    private static void AddPlutoniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Pu");
        element.PhysicalProperties = new PhysicalProperties(175, 1.28, 48.0, 3505, 912.5);
    }

    private static void AddAmericiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Am");
        element.PhysicalProperties = new PhysicalProperties(175, 1.13, 9.9, 2880, 1449);
    }

    private static void AddCuriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cm");
        element.PhysicalProperties = new PhysicalProperties(174, 1.28, 27.2, 3383, 1618);
    }

    private static void AddBerkeliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bk");
        element.PhysicalProperties = new PhysicalProperties(170, 1.30, 0.0, 2900, 1323);
    }

    private static void AddCaliforniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cf");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 1743, 1173);
    }

    private static void AddEinsteiniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Es");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 1269, 1133);
    }

    private static void AddFermiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fm");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 0, 1800);
    }

    private static void AddMendeleviumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Md");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 0, 1100);
    }

    private static void AddNobeliumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("No");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 0, 1100);
    }

    private static void AddLawrenciumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lr");
        element.PhysicalProperties = new PhysicalProperties(186, 1.30, 0.0, 0, 1900);
    }

    private static void AddRutherfordiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rf");
        element.PhysicalProperties = new PhysicalProperties(157, 0.00, 0.0, 5800, 2400);
    }

    private static void AddDubniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Db");
        element.PhysicalProperties = new PhysicalProperties(149, 0.00, 0.0, 0, 0);
    }

    private static void AddSeaborgiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Sg");
        element.PhysicalProperties = new PhysicalProperties(143, 0.00, 0.0, 0, 0);
    }

    private static void AddBohriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Bh");
        element.PhysicalProperties = new PhysicalProperties(141, 0.00, 0.0, 0, 0);
    }

    private static void AddHassiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Hs");
        element.PhysicalProperties = new PhysicalProperties(134, 0.00, 0.0, 0, 0);
    }

    private static void AddMeitneriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mt");
        element.PhysicalProperties = new PhysicalProperties(129, 0.00, 0.0, 0, 0);
    }

    private static void AddDarmstadtiumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ds");
        element.PhysicalProperties = new PhysicalProperties(128, 0.00, 0.0, 0, 0);
    }

    private static void AddRoentgeniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Rg");
        element.PhysicalProperties = new PhysicalProperties(121, 0.00, 0.0, 0, 0);
    }

    private static void AddCoperniciumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Cn");
        element.PhysicalProperties = new PhysicalProperties(122, 0.00, 0.0, 357, 283);
    }

    private static void AddNihoniumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Nh");
        element.PhysicalProperties = new PhysicalProperties(136, 0.00, 0.0, 1430, 700);
    }

    private static void AddFleroviumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Fl");
        element.PhysicalProperties = new PhysicalProperties(143, 0.00, 0.0, 210, 340);
    }

    private static void AddMoscoviumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Mc");
        element.PhysicalProperties = new PhysicalProperties(162, 0.00, 0.0, 1400, 670);
    }

    private static void AddLivermoriumPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Lv");
        element.PhysicalProperties = new PhysicalProperties(175, 0.00, 0.0, 1085, 709);
    }

    private static void AddTennessinePhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Ts");
        element.PhysicalProperties = new PhysicalProperties(165, 0.00, 0.0, 883, 723);
    }

    private static void AddOganessonPhysicalPropertyData(PeriodicTable table)
    {
        Element element = table.Search("Og");
        element.PhysicalProperties = new PhysicalProperties(157, 0.00, 0.0, 350, 325);
    }
}
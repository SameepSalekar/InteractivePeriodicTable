using System.Windows.Forms;
using System.Drawing;
using System.Linq;

namespace Project3GUI;

public partial class Form1 : Form
{
    private Element selectedElement;
    private Button showShellChartButton;
    private Button moreInfoButton;
    private Panel extraInfoPanel;
    private TextBox extraInfoBox;
    private PeriodicTable periodicTable;
    private Panel shellChartPanel;
    private Button closeShellChartButton;
    private List<Button> energyLevelButtons = new List<Button>();
    private Panel energyLevelInfoPanel;
    private TextBox infoBox;
    private TextBox searchBox;
    private TextBox molarMassInputBox;
    private TextBox molarMassOutputBox;
    private TextBox massPercentageOutputBox;
    private MolarMassCalculator molarMassCalculator; 
    private Dictionary<string, Button> elementButtons = new Dictionary<string, Button>();
    private string currentExtraInfoView = "";
    public Form1()
    {
        InitializeComponent();

        WindowState = FormWindowState.Maximized;

        periodicTable = ElementData.CreatePeriodicTable();

        Text = "Interactive Periodic Table";


        CreateSearchBar();
        CreatePeriodicTableButtons();
        CreateInfoPanel();


    }

    private string ToScientificNotation(double value)
    {
        if (double.IsPositiveInfinity(value))
            return "∞";

        if (double.IsNegativeInfinity(value))
            return "-∞";

        if (double.IsNaN(value))
            return "N/A";
            
        if (value == 0)
            return "0";
        
        string[] superscripts =
        {
            "⁰","¹","²","³","⁴","⁵","⁶","⁷","⁸","⁹"
        };

        string scientific = value.ToString("0.###E+0");
        string[] parts = scientific.Split('E');
        int exponent = int.Parse(parts[1]);
        string exponentText = "";

        if (exponent < 0)
        {
            exponentText += "⁻";
            exponent = Math.Abs(exponent);
        }

        foreach (char digit in exponent.ToString())
        {
            exponentText += superscripts[digit - '0'];
        }

        return $"{parts[0]} × 10{exponentText}";
    }

    private void CreatePeriodicTableButtons()
    {
        int startX = 20;
        int startY = 50;
        int size = 62;
        int gap = 5;

        void Add(string symbol, int group, int period)
        {
            int x = startX + (group - 1) * (size + gap);
            int y = startY + (period - 1) * (size + gap);

            AddElementButton(symbol, x, y);
        }

        void AddFBlock(string symbol, int column, int row)
        {
            int x = startX + (column - 1) * (size + gap);
            int y = startY + row * (size + gap);

            AddElementButton(symbol, x, y);
        }

        // Period 1
        Add("H", 1, 1);
        Add("He", 18, 1);

        // Period 2
        Add("Li", 1, 2);
        Add("Be", 2, 2);
        Add("B", 13, 2);
        Add("C", 14, 2);
        Add("N", 15, 2);
        Add("O", 16, 2);
        Add("F", 17, 2);
        Add("Ne", 18, 2);

        // Period 3
        Add("Na", 1, 3);
        Add("Mg", 2, 3);
        Add("Al", 13, 3);
        Add("Si", 14, 3);
        Add("P", 15, 3);
        Add("S", 16, 3);
        Add("Cl", 17, 3);
        Add("Ar", 18, 3);

        // Period 4
        Add("K", 1, 4);
        Add("Ca", 2, 4);
        Add("Sc", 3, 4);
        Add("Ti", 4, 4);
        Add("V", 5, 4);
        Add("Cr", 6, 4);
        Add("Mn", 7, 4);
        Add("Fe", 8, 4);
        Add("Co", 9, 4);
        Add("Ni", 10, 4);
        Add("Cu", 11, 4);
        Add("Zn", 12, 4);
        Add("Ga", 13, 4);
        Add("Ge", 14, 4);
        Add("As", 15, 4);
        Add("Se", 16, 4);
        Add("Br", 17, 4);
        Add("Kr", 18, 4);

        // Period 5
        Add("Rb", 1, 5);
        Add("Sr", 2, 5);
        Add("Y", 3, 5);
        Add("Zr", 4, 5);
        Add("Nb", 5, 5);
        Add("Mo", 6, 5);
        Add("Tc", 7, 5);
        Add("Ru", 8, 5);
        Add("Rh", 9, 5);
        Add("Pd", 10, 5);
        Add("Ag", 11, 5);
        Add("Cd", 12, 5);
        Add("In", 13, 5);
        Add("Sn", 14, 5);
        Add("Sb", 15, 5);
        Add("Te", 16, 5);
        Add("I", 17, 5);
        Add("Xe", 18, 5);

        // Period 6 main row
        Add("Cs", 1, 6);
        Add("Ba", 2, 6);
        Add("La", 3, 6);
        Add("Hf", 4, 6);
        Add("Ta", 5, 6);
        Add("W", 6, 6);
        Add("Re", 7, 6);
        Add("Os", 8, 6);
        Add("Ir", 9, 6);
        Add("Pt", 10, 6);
        Add("Au", 11, 6);
        Add("Hg", 12, 6);
        Add("Tl", 13, 6);
        Add("Pb", 14, 6);
        Add("Bi", 15, 6);
        Add("Po", 16, 6);
        Add("At", 17, 6);
        Add("Rn", 18, 6);

        // Period 7 main row
        Add("Fr", 1, 7);
        Add("Ra", 2, 7);
        Add("Ac", 3, 7);
        Add("Rf", 4, 7);
        Add("Db", 5, 7);
        Add("Sg", 6, 7);
        Add("Bh", 7, 7);
        Add("Hs", 8, 7);
        Add("Mt", 9, 7);
        Add("Ds", 10, 7);
        Add("Rg", 11, 7);
        Add("Cn", 12, 7);
        Add("Nh", 13, 7);
        Add("Fl", 14, 7);
        Add("Mc", 15, 7);
        Add("Lv", 16, 7);
        Add("Ts", 17, 7);
        Add("Og", 18, 7);

        // Lanthanides row
        AddFBlock("Ce", 4, 8);
        AddFBlock("Pr", 5, 8);
        AddFBlock("Nd", 6, 8);
        AddFBlock("Pm", 7, 8);
        AddFBlock("Sm", 8, 8);
        AddFBlock("Eu", 9, 8);
        AddFBlock("Gd", 10, 8);
        AddFBlock("Tb", 11, 8);
        AddFBlock("Dy", 12, 8);
        AddFBlock("Ho", 13, 8);
        AddFBlock("Er", 14, 8);
        AddFBlock("Tm", 15, 8);
        AddFBlock("Yb", 16, 8);
        AddFBlock("Lu", 17, 8);

        // Actinides row
        AddFBlock("Th", 4, 9);
        AddFBlock("Pa", 5, 9);
        AddFBlock("U", 6, 9);
        AddFBlock("Np", 7, 9);
        AddFBlock("Pu", 8, 9);
        AddFBlock("Am", 9, 9);
        AddFBlock("Cm", 10, 9);
        AddFBlock("Bk", 11, 9);
        AddFBlock("Cf", 12, 9);
        AddFBlock("Es", 13, 9);
        AddFBlock("Fm", 14, 9);
        AddFBlock("Md", 15, 9);
        AddFBlock("No", 16, 9);
        AddFBlock("Lr", 17, 9);
    }

    private void CreateSearchBar()
    {
        Label searchLabel = new Label();
        searchLabel.Text = "Search";
        searchLabel.Left = 20;
        searchLabel.Top = 10;
        searchLabel.Width = 60;
        Controls.Add(searchLabel);

        searchBox = new TextBox();
        searchBox.Left = 80;
        searchBox.Top = 7;
        searchBox.Width = 250;
        searchBox.TextChanged += SearchBox_TextChanged;
        Controls.Add(searchBox);
    }


    private void CreateInfoPanel()
    {
        infoBox = new TextBox();
        infoBox.Left = 1240;
        infoBox.Top = 80;
        infoBox.Width = 260;
        infoBox.Height = 230;
        infoBox.Multiline = true;
        infoBox.ReadOnly = true;
        infoBox.ScrollBars = ScrollBars.Vertical;
        Controls.Add(infoBox);


        moreInfoButton = new Button();
        moreInfoButton.Text = "Provide more info";
        moreInfoButton.Left = 1240;
        moreInfoButton.Top = 330;
        moreInfoButton.Width = 170;
        moreInfoButton.Height = 45;
        moreInfoButton.Click += MoreInfoButton_Click;
        Controls.Add(moreInfoButton);

        shellChartPanel = new Panel();
        shellChartPanel.Left = 1502;
        shellChartPanel.Top = 80;
        shellChartPanel.Width = 285;
        shellChartPanel.Height = 260;
        shellChartPanel.BackColor = Color.White;
        shellChartPanel.BorderStyle = BorderStyle.FixedSingle;
        shellChartPanel.Visible = false;
        Controls.Add(shellChartPanel);

        closeShellChartButton = new Button();
        closeShellChartButton.Text = "X";
        closeShellChartButton.Width = 30;
        closeShellChartButton.Height = 28;
        closeShellChartButton.Left = shellChartPanel.Right - 35;
        closeShellChartButton.Top = shellChartPanel.Top + 15;
        closeShellChartButton.Visible = false;
        closeShellChartButton.Click += (sender, e) =>
        {
            HideShellChartDisplay();
        };
        Controls.Add(closeShellChartButton);

        energyLevelInfoPanel = new Panel();
        energyLevelInfoPanel.Width = 210;
        energyLevelInfoPanel.Height = 85;
        energyLevelInfoPanel.BorderStyle = BorderStyle.FixedSingle;
        energyLevelInfoPanel.BackColor = Color.White;
        energyLevelInfoPanel.Visible = false;
        Controls.Add(energyLevelInfoPanel);



        CreateExtraInfoPanel();
        molarMassCalculator = new MolarMassCalculator(periodicTable);
        CreateMolarMassCalculatorPanel();       
    }

    private void AddElementButton(string symbol, int x, int y)
    {
        Element element = periodicTable.Search(symbol);
        
        Button button = new Button();

        button.Text = $"{element.AtomicNumber}\r\n{element.Symbol}\r\n{element.AtomicMass:0.###}";
        button.Left = x;
        button.Top = y;
        button.Width = 62;
        button.Height = 62;

        button.Font = new Font("Arial", 7, FontStyle.Regular);
        button.TextAlign = ContentAlignment.MiddleCenter;

        button.BackColor = GetElementColor(symbol);

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        elementButtons[symbol] = button;


        button.Click += (sender, e) =>
        {
            DisplayElementInfo(element);
        };

        Controls.Add(button);
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e)
    {
        string query = searchBox.Text.Trim();
        ResetButtonStyles();

        if (string.IsNullOrEmpty(query))
        {
            return;
        }

        Element? matchedElement = FindMatchingElement(query);

        if (matchedElement == null)
        {
            return;
        }
        HighlightGroupAndPeriod(matchedElement);
        HighlightSelectedElement(matchedElement);
    }

    private Element? FindMatchingElement(string query)
    {
        Element exactMatch = periodicTable.Search(query);
        
        if (exactMatch != null)
        {
            return exactMatch;
        }

        return periodicTable.Elements.FirstOrDefault(element => 
        element.Name.StartsWith(query, StringComparison.OrdinalIgnoreCase) || 
        element.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || 
        element.Symbol.Equals(query, StringComparison.OrdinalIgnoreCase));
    }

    private void ResetButtonStyles()
    {
        foreach (var pair in elementButtons)
        {
            string symbol = pair.Key;
            Button button = pair.Value;

            button.BackColor = GetElementColor(symbol);
            button.FlatAppearance.BorderColor = Color.Gray;
            button.FlatAppearance.BorderSize = 1;
        }
    }

    private void HighlightGroupAndPeriod(Element selectedElement)
    {
        foreach (Element element in periodicTable.Elements)
        {
            if (!elementButtons.ContainsKey(element.Symbol))
            continue;
            
            Button button = elementButtons[element.Symbol];

            if (element.Group == selectedElement.Group || element.Period == selectedElement.Period)
            {
                button.BackColor = Color.Yellow;
            }
        }
    }

    private void HighlightSelectedElement(Element selectedElement)
    {
        if (!elementButtons.ContainsKey(selectedElement.Symbol))
        return;

        Button selectedButton = elementButtons[selectedElement.Symbol];

        selectedButton.BackColor = GetElementColor(selectedElement.Symbol);
        selectedButton.FlatAppearance.BorderColor = Color.DarkRed;
        selectedButton.FlatAppearance.BorderSize = 2;
        selectedButton.TextAlign = ContentAlignment.MiddleCenter;
        selectedButton.Font = new Font("Arial", 6.5f, FontStyle.Regular);
        selectedButton.Padding = new Padding(0);
    }

    private Color GetElementColor(string symbol)
    {
        // Purple Nonmetals
        if (new []{"H", "C", "N", "O", "P", "S", "Se"}.Contains(symbol))
        return Color.Plum;

        // Alkali Metals
        if (new []{"Li", "Na", "K", "Rb", "Cs", "Fr"}.Contains(symbol))
        return Color.Red;

        // Alkaline Earth Metals
        if (new []{"Be", "Mg", "Ca", "Sr", "Ba", "Ra"}.Contains(symbol))
        return Color.Orange;

        // Transition Metals (Excluding Lanthanides and Actinides)
        if (new []
        {
            "Sc","Ti","V","Cr","Mn","Fe","Co","Ni","Cu","Zn",
            "Y","Zr","Nb","Mo","Tc","Ru","Rh","Pd","Ag","Cd",
            "Hf","Ta","W","Re","Os","Ir","Pt","Au","Hg",
            "Rf","Db","Sg","Bh","Hs","Mt","Ds","Rg","Cn"    
        }.Contains(symbol))
        return Color.Gold;

        // Lanthanides
        if (new[]
        {
            "La","Ce","Pr","Nd","Pm","Sm","Eu",
            "Gd","Tb","Dy","Ho","Er","Tm","Yb","Lu"
        }.Contains(symbol))
        return Color.LightGreen;   

        // Actinides
        if (new[]
        {
            "Ac","Th","Pa","U","Np","Pu","Am",
            "Cm","Bk","Cf","Es","Fm","Md","No","Lr"
        }.Contains(symbol))
        return Color.FromArgb(107, 142, 35);

        // Metalloids
        if (new[]{"B", "Si", "Ge", "As", "Sb", "Te", "Po"}.Contains(symbol))
        return Color.SkyBlue;

        // Post-Transition Elements
        if (new[]
        {
            "Al","Ga","In","Tl","Nh",
            "Fl","Pb","Sn","Bi","Mc","Lv"
        }.Contains(symbol))
        return Color.FromArgb(207,250,32);

        // Halogens
        if (new[]{"F", "Cl", "Br", "I", "At", "Ts"}.Contains(symbol))return Color.LightPink;

        // Noble Gases
        if (new[]{"He", "Ne", "Ar", "Kr", "Xe", "Rn", "Og"}.Contains(symbol))return Color.Violet;

        return Color.LightGray;
    }

    private void DisplayElementInfo(Element element)
    {
        if (element == null)
        {
            infoBox.Text = "Element not found.";
            return;
        }

        selectedElement = element;
        HideShellChartDisplay();

        infoBox.Text =
            $"Name:     {element.Name}\r\n" +
            $"Symbol:   {element.Symbol}\r\n" +
            $"Atomic Number:  {element.AtomicNumber}\r\n" +
            $"Mass Number:    {element.MassNumber}\r\n" +
            $"Neutron Count:  {element.NeutronCount}\r\n" +
            $"Group Name:     {element.GroupName}\r\n" +
            $"Atomic Mass:    {element.AtomicMass}\r\n" +
            $"Group:          {element.Group}\r\n" +
            $"Period:         {element.Period}\r\n" +
            $"Classification: {element.Classification}\r\n" +
            $"Natural State:  {element.NaturalState}";
        
        RefreshCurrentExtraInfoView();
    }

    private void CreateExtraInfoPanel()
    {
        extraInfoPanel = new Panel();
        extraInfoPanel.Left = 1280;
        extraInfoPanel.Top = 470;
        extraInfoPanel.Width = 550;
        extraInfoPanel.Height = 300;
        extraInfoPanel.BorderStyle = BorderStyle.FixedSingle;
        extraInfoPanel.Visible = false;
        Controls.Add(extraInfoPanel);

        Button closeButton = new Button();
        closeButton.Text = "X";
        closeButton.Left = 500;
        closeButton.Top = 5;
        closeButton.Width = 40;
        closeButton.Height = 30;
        closeButton.Click += (sender, e) =>
        {
            extraInfoPanel.Visible = false;
        };
        extraInfoPanel.Controls.Add(closeButton);

        Button typeButton  = CreateDetailButton("Element Type",20,45);
        typeButton.Click += (sender, e) => ShowElementTypeInfo();

        Button isotopeButton = CreateDetailButton("Isotopes", 20, 90);
        isotopeButton.Click += (sender, e) => ShowIsotopeInfo();

        Button electronButton = CreateDetailButton("Electron Configuration", 20, 135);
        electronButton.Click += (sender, e) => ShowElectronConfigInfo();

        Button physicalButton = CreateDetailButton("Physical Properties", 20, 180);
        physicalButton.Click += (sender, e) => ShowPhysicalPropertiesInfo();

        Button electricalButton = CreateDetailButton("Electrical Properties", 20, 225);
        electricalButton.Click += (sender, e) => ShowElectricalPropertiesInfo();

        extraInfoBox = new TextBox();
        extraInfoBox.Left = 220;
        extraInfoBox.Top = 45;
        extraInfoBox.Width = 330;
        extraInfoBox.Height = 180;
        extraInfoBox.Multiline = true;
        extraInfoBox.ReadOnly = true;
        extraInfoBox.ScrollBars = ScrollBars.Vertical;
        extraInfoPanel.Controls.Add(extraInfoBox);

        showShellChartButton = new Button();
        showShellChartButton.Text = "Show Shell Chart";
        showShellChartButton.Left = 220;
        showShellChartButton.Top = 235;
        showShellChartButton.Width = 160;
        showShellChartButton.Height = 35;
        showShellChartButton.Visible = false;
        showShellChartButton.Click += ShowShellChartButton_Click;
        extraInfoPanel.Controls.Add(showShellChartButton);

    }

    private Button CreateDetailButton(string text, int x, int y)
    {
        Button button = new Button();
        button.Text = text;
        button.Left = x;
        button.Top = y;
        button.Width = 180;
        button.Height = 35;
        extraInfoPanel.Controls.Add(button);
        return button;
    }

    private void MoreInfoButton_Click(object? sender, EventArgs e)
    {
        if (selectedElement == null)
        {
            MessageBox.Show("Please select an element first. ");
            return;
        }

        extraInfoPanel.Visible = true;
        HideShellChartDisplay();
        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = false;
        currentExtraInfoView = "";
        extraInfoBox.Text = "Click any of the following buttons to view more information.";
    }

    private void ShowElementTypeInfo()
    {
        currentExtraInfoView = "Element Type";

        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = false;

        extraInfoBox.Text =
        $"Element Type: {selectedElement.Classification}\r\n\r\n" +
        $"Group Name: {selectedElement.GroupName}\r\n" +
        $"Conductivity: {selectedElement.GetConductivity()}";
    }

    private void ShowIsotopeInfo()
    {
        currentExtraInfoView = "Isotopes";

        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = false;

        if (selectedElement.Isotopes == null || selectedElement.Isotopes.Count == 0)
        {
            extraInfoBox.Text = "No isotope information available.";
            return;
        }

        extraInfoBox.Text = "";
        foreach (Isotope isotope in selectedElement.Isotopes)
        {
            extraInfoBox.Text +=
            $"Isotope Name: {isotope.IsotopeName}\r\n" + 
            $"Mass Number: {isotope.MassNumber}\r\n" +
            $"Atomic Mass: {isotope.AtomicMass}\r\n" +
            $"Mass in AMU: {isotope.MassInAMU}\r\n" +
            $"Natural Abundance: {isotope.NaturalAbunduce}%\r\n\r\n";
        }
    }

    private void ShowElectronConfigInfo()
    {
        currentExtraInfoView = "Electron";

        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = true;

        if (selectedElement.ElectronConfiguration == null)
        {
            extraInfoBox.Visible = true;
            shellChartPanel.Visible = false;
            showShellChartButton.Visible = false;

            extraInfoBox.Text = "No electronic configuration information available here.";
            return;
        }

        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = true;

        extraInfoBox.Text =
            $"Complete Configuration: {selectedElement.ElectronConfiguration.Configuration}\r\n" +
            $"Noble Gas Configuration: {selectedElement.ElectronConfiguration.NobleGasConfiguration}\r\n" +
            $"Valence Electrons: {selectedElement.ElectronConfiguration.ValenceElectrons}\r\n" +
            $"Effective Nuclear Charge: {selectedElement.ElectronConfiguration.EffectiveNuclearCharge}";
    }
    private void ShowPhysicalPropertiesInfo()
    {
        currentExtraInfoView = "Physical Properties";

        extraInfoBox.Visible = true;
        shellChartPanel.Visible = false;
        showShellChartButton.Visible = false;

        if (selectedElement.PhysicalProperties == null)
        {
            extraInfoBox.Text = "No physical properties available.";
            return;
        }

        PhysicalProperties p = selectedElement.PhysicalProperties;


        extraInfoBox.Text =
            $"Atomic Radius: {p.AtomicRadius} pm\r\n" +
            $"Electronegativity: {p.Electronegativity}\r\n" +
            $"Electron Affinity: {p.ElectronAffinity} kJ/mol\r\n" +
            $"Boiling Point: {p.BoilingPoint} K\r\n" +
            $"Melting Point: {p.MeltingPoint} K";

    }

    private void ShowElectricalPropertiesInfo()
    {
        currentExtraInfoView = "Electrical Properties";

        extraInfoBox.Visible = true;
        showShellChartButton.Visible = false;

        if (selectedElement.ElectricalProperties == null)
        {

            extraInfoBox.Text = "No electrical properties available.";
            return;
        }

        ElectricalProperties e = selectedElement.ElectricalProperties;

        extraInfoBox.Text = 
            $"Conductivity: {ToScientificNotation(e.Conductivity)} S/m\r\n" +
            $"Resistivity: {ToScientificNotation(e.Resistivity)} Ω·m\r\n" +
            $"Realative Permeability: {ToScientificNotation(e.Permeability)}\r\n" +
            $"Relative Permittivity: {ToScientificNotation(e.Permittivity)}";
    }

    private void HideShellChartDisplay()
    {
        shellChartPanel.Visible = false;
        closeShellChartButton.Visible = false;
        energyLevelInfoPanel.Visible = false;

        foreach (Button button in energyLevelButtons)
        {
            button.Visible = false;
        }
    }

    private void CreateEnergyLevelButtons()
    {
        foreach (Button button in energyLevelButtons)
        {
            Controls.Remove(button);
            button.Dispose();
        }
        energyLevelButtons.Clear();
        List<int> shells = selectedElement.ElectronConfiguration.ShellChart.Shells;

        int startX = shellChartPanel.Right + 15;
        int startY = shellChartPanel.Top + 10;

        for (int i = 0; i < shells.Count; i++)
        {
            int levelNumber = i + 1;
            int electronCount = shells[i];

            Button levelButton = new Button();

            levelButton.Text = $"Level {levelNumber}";
            levelButton.Width = 90;
            levelButton.Height = 30;

            levelButton.Left = startX;
            levelButton.Top = startY + i * 38;

            levelButton.Click += (sender, e) =>
            {
                ShowEnergyLevelInfo(levelNumber, electronCount);
            };
            energyLevelButtons.Add(levelButton);
            Controls.Add(levelButton);
            levelButton.BringToFront(); 
        }
    }

    private void ShowEnergyLevelInfo(int levelNumber, int electronCount)
    {
        energyLevelInfoPanel.Controls.Clear();

        energyLevelInfoPanel.Left = shellChartPanel.Left + 20;
        energyLevelInfoPanel.Top = shellChartPanel.Bottom + 20;

        Label infoLabel = new Label();
        infoLabel.Left = 10;
        infoLabel.Top = 10;
        infoLabel.Width = 170;
        infoLabel.Height = 55;
        infoLabel.Text = $"Energy level = {levelNumber}\r\n" + 
        $"Electrons = {electronCount}";

        Button closeButton = new Button();

        closeButton.Text = "X";
        closeButton.Width = 28;
        closeButton.Height =28;
        closeButton.Left = 175;
        closeButton.Top = 2;

        closeButton.Click += (sender, e) =>
        {
            energyLevelInfoPanel.Visible = false;
        };

        energyLevelInfoPanel.Controls.Add(infoLabel);
        energyLevelInfoPanel.Controls.Add(closeButton);

        energyLevelInfoPanel.Visible = true;
        energyLevelInfoPanel.BringToFront();
    }


    private void ShowShellChartButton_Click(object? sender, EventArgs e)
    {
        if (selectedElement == null || 
        selectedElement.ElectronConfiguration == null || 
        selectedElement.ElectronConfiguration.ShellChart == null)
        {
            MessageBox.Show("No shell chart information is available");
            return;
        }

        selectedElement.ElectronConfiguration.ShellChart.GeneralShellsFromAtomicNumber(selectedElement.AtomicNumber);
        
        shellChartPanel.Visible = true;
        closeShellChartButton.Visible = true;
        closeShellChartButton.BringToFront();
        energyLevelInfoPanel.Visible = false;

        shellChartPanel.Paint -= ShellChartPanel_Paint; 
        shellChartPanel.Paint += ShellChartPanel_Paint; 

        shellChartPanel.Invalidate();
        CreateEnergyLevelButtons();        
    }

    private void ShellChartPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (selectedElement == null || selectedElement.ElectronConfiguration == null || selectedElement.ElectronConfiguration.ShellChart == null)
        {
            return;
        }

        selectedElement.ElectronConfiguration.ShellChart.DrawShellChart(e.Graphics, shellChartPanel.Width, shellChartPanel.Height);

    }

    private void CreateMolarMassCalculatorPanel()
    {
        int startX = 20;
        int startY = 720;
        Panel molarPanel = new Panel();
        molarPanel.Left = startX;
        molarPanel.Top = startY;
        molarPanel.Width = 1180;
        molarPanel.Height = 210;
        molarPanel.BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(molarPanel);

        Label titleLabel = new Label();
        titleLabel.Text = "Molar Mass Calculator";
        titleLabel.Left = 15;
        titleLabel.Top = 10;
        titleLabel.Width = 400;
        titleLabel.Font = new Font("Arial", 10, FontStyle.Regular);
        molarPanel.Controls.Add(titleLabel);


        Label inputLabel = new Label();
        inputLabel.Text = "INPUT";
        inputLabel.Left = 15;
        inputLabel.Top = 50;
        inputLabel.Width = 120;
        inputLabel.Font = new Font("Arial", 12, FontStyle.Bold);
        molarPanel.Controls.Add(inputLabel);

        molarMassInputBox = new TextBox();
        molarMassInputBox.Left = 15;
        molarMassInputBox.Top = 80;
        molarMassInputBox.Width = 760;
        molarMassInputBox.Height = 45;
        molarMassInputBox.Font = new Font("Arial", 18, FontStyle.Regular);
        molarMassInputBox.TextChanged += MolarMassInputBox_TextChanged;
        molarPanel.Controls.Add(molarMassInputBox);

        Label molarMassLabel = new Label();
        molarMassLabel.Text = "MOLAR MASS";
        molarMassLabel.Left = 15;
        molarMassLabel.Top = 140;
        molarMassLabel.Width = 180;
        molarMassLabel.Font = new Font("Arial", 12, FontStyle.Bold);
        molarPanel.Controls.Add(molarMassLabel);

        molarMassOutputBox = new TextBox();
        molarMassOutputBox.Left = 200;
        molarMassOutputBox.Top = 135;
        molarMassOutputBox.Width = 575;
        molarMassOutputBox.Height = 40;
        molarMassOutputBox.Font = new Font("Arial", 13, FontStyle.Regular);
        molarMassOutputBox.ReadOnly = true;
        molarPanel.Controls.Add(molarMassOutputBox);

        Label percentLabel = new Label();
        percentLabel.Text = "MASS %";
        percentLabel.Left = 810;
        percentLabel.Top = 50;
        percentLabel.Width = 180;
        percentLabel.Font = new Font("Arial", 10, FontStyle.Bold);
        molarPanel.Controls.Add(percentLabel);

        massPercentageOutputBox = new TextBox();
        massPercentageOutputBox.Left = 810;
        massPercentageOutputBox.Top = 80;
        massPercentageOutputBox.Width = 330;
        massPercentageOutputBox.Height = 95;
        massPercentageOutputBox.Multiline = true;
         massPercentageOutputBox.ReadOnly = true;
        massPercentageOutputBox.ScrollBars = ScrollBars.Vertical;
        molarPanel.Controls.Add(massPercentageOutputBox);


    }


private void MolarMassInputBox_TextChanged(object? sender, EventArgs e) // (^~`~^)
{
    string formula = molarMassInputBox.Text.Trim();

    int cursorPosition = molarMassInputBox.SelectionStart;

    molarMassInputBox.TextChanged -= MolarMassInputBox_TextChanged;

    molarMassInputBox.Text = FormatFormulaWithSubscripts(formula);

    molarMassInputBox.SelectionStart = Math.Min(cursorPosition, molarMassInputBox.Text.Length);

    molarMassInputBox.TextChanged += MolarMassInputBox_TextChanged;

    formula = molarMassInputBox.Text.Trim();


    if (string.IsNullOrEmpty(formula))
    {
        molarMassOutputBox.Text = "";
        massPercentageOutputBox.Text = "";
        return;
    }

    try
    {
        MolarMassResult result = molarMassCalculator.Calculate(formula);

        molarMassOutputBox.Text = $"{result.TotalMolarMass:0.###} g/mol";

        string percentText = "";

        foreach (var pair in result.ElementPercentages)
        {
            percentText += $"{pair.Key}: {pair.Value:0.##}%\r\n";
        }

        if (result.HydrateWaterMass > 0)
        {
            percentText += $"\r\nNon-hydrate part: {result.NonHydratePercentage:0.##}%";
            percentText += $"\r\nH₂O part: {result.HydrateWaterPercentage:0.##}%";
        }

        massPercentageOutputBox.Text = percentText;
    }
    catch
    {
        molarMassOutputBox.Text = "Invalid formula";
        massPercentageOutputBox.Text = "";
    }
}
    private void RefreshCurrentExtraInfoView()
    {
        if (!extraInfoPanel.Visible)
            return;
        
        HideShellChartDisplay();

        if (currentExtraInfoView == "Element Type")
        {
            ShowElementTypeInfo();
        }
        else if (currentExtraInfoView == "Isotopes")
        {
            ShowIsotopeInfo();
        }
        else if (currentExtraInfoView == "Electron")
        {
            ShowElectronConfigInfo();
        }
        else if (currentExtraInfoView == "Physical Properties")
        {
            ShowPhysicalPropertiesInfo();
        }
        else if (currentExtraInfoView == "Electrical Properries")
        {
            ShowElectricalPropertiesInfo();
        }
    }

    private string FormatFormulaWithSubscripts(string formula)
    {
        formula = formula.Replace(".", "⋅");

        string result = "";
        for (int i = 0; i < formula.Length; i++)
        {
            char c = formula[i];

            if (char.IsDigit(c))
            {
                if (i > 0 && formula[i - 1] == '⋅')
                {
                    result += c;
                }
                else
                {
                    result += c switch
                    {
                        '0' => '₀',
                        '1' => '₁',
                        '2' => '₂',
                        '3' => '₃',
                        '4' => '₄',
                        '5' => '₅',
                        '6' => '₆',
                        '7' => '₇',
                        '8' => '₈',
                        '9' => '₉',
                        _ => c
                    };
                }
            }

            else
            {
                result += c;
            }

        }
        return result;
    }
}
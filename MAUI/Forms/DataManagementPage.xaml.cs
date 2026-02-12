namespace MAUI.Forms;
using User;
using MAUI.Forms.AddItemsForms;

public partial class DataManagementPage : ContentPage
{
    private IDataManager dm;
    private readonly string path = @"..\..\data.txt";

    public DataManagementPage()
	{
		InitializeComponent();
        dm = AppData.Instance; // Inicializē datu pārvaldnieku no AppData
    }

    private void btnTestData_Clicked(object sender, EventArgs e)
    {
        dm.createTestData();        // Izsauc createTestData metodi, lai izveidotu testa datus
        lblData.Text = dm.Print();
    }

    private void btnReset_Clicked(object sender, EventArgs e)
    {
        dm.reset();
        lblData.Text = string.Empty;
    }

    private void btnSave_Clicked(object sender, EventArgs e)
    {
        dm.Save(null);
    }

    private void btnLoad_Clicked(object sender, EventArgs e)
    {
        dm.Load(null);
        lblData.Text = dm.Print();
    }

    private void btnPrint_Clicked(object sender, EventArgs e)
    {
        lblData.Text = dm.Print();  // Izsauc Print metodi, lai parādītu datus
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        lblData.Text = dm.Print();  // Atjaunina datus, kad lapa tiek ielādēta
    }
}
namespace MAUI.Forms;

public partial class AddItemsPage : ContentPage
{
	public AddItemsPage()
	{
		InitializeComponent();
	}

    private async void AddITSupportClicked(object sender, EventArgs e)  // pievienot IT Support pogas funkcionalitāte
    {
        var its = new AddItemsForms.AddITSupport(); // izveido jaunu lapu, lai pievienotu IT Support
        await Navigation.PushAsync(its);
    }

    private async void AddTicketClicked(object sender, EventArgs e)     // pievienot Ticket pogas funkcionalitāte
    {
        var tc = new AddItemsForms.AddTicket();
        await Navigation.PushAsync(tc);
    }

    private async void AddAssignmentClicked(object sender, EventArgs e) // pievienot Assignment pogas funkcionalitāte
    {
        var asg = new AddItemsForms.AddAssignment();
        await Navigation.PushAsync(asg);
    }
}
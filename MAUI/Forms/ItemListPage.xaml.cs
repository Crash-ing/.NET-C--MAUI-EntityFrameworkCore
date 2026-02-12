namespace MAUI.Forms;
using Users;
using User;
using MAUI.Forms.AddItemsForms;
using System.Linq;

// grupa priekš CollectionView, lai atdalītu objektus pēc veida
public class ItemGroup : List<object>
{
    public string Name { get; private set; }
    public ItemGroup(string name, IEnumerable<object> items) : base(items)  // konstruktorā tiek nodota grupa un tās elementi
    {
        Name = name;
    }
}

public partial class ItemListPage : ContentPage
{
    private ObjectAddManager obj;
    private IRemove rf;

    public ItemListPage()
	{
		InitializeComponent();
        obj = AppData.Instance.oam;
        rf = obj;
        cVList.ItemsSource = GetGroupedItems();
    }
    
    private async void EditClicked(object sender, EventArgs e)  // pogas Edit apstrāde
    {
        var b = sender as Button;
        if (b != null)
        {
            if (b.BindingContext is Ticket) // pārbauda, vai BindingContext ir Ticket objekts
            {
                var ticket = (Ticket)b.BindingContext;  // iegūst Ticket objektu no BindingContext
                var tickPage = new AddTicket(ticket);   // izveido jaunu AddTicket lapu, nododot Ticket objektu
                await Navigation.PushAsync(tickPage);   // pāriet uz AddTicket lapu
            }
            else if (b.BindingContext is Assignement)
            {
                var ass = (Assignement)b.BindingContext;
                var assPage = new AddAssignment(ass);
                await Navigation.PushAsync(assPage);
            }
            else if (b.BindingContext is ITSupport)
            {
                var its = (ITSupport)b.BindingContext;
                var itsPage = new AddITSupport(its);
                await Navigation.PushAsync(itsPage);
            }
        }
    }

    private async void DeleteClicked(object sender, EventArgs e)    // pogas Delete apstrāde, noņem objektu no saraksta
    {
        if (sender is Button btn && btn.BindingContext is object item)
        {
            bool answer = await DisplayAlert("Question?", "vai gribāt dzēst? " + item.ToString(), "yes", "no");
            if (!answer) return;

            rf.Remove(item);
            cVList.ItemsSource = null;
            cVList.ItemsSource = GetGroupedItems();
        }
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e) // atjaunina lapu
    {
        obj = AppData.Instance.oam;
        rf = obj;

        cVList.ItemsSource = null;
        cVList.ItemsSource = GetGroupedItems();
    }

    private List<ItemGroup> GetGroupedItems()   // sadala objektus grupās pēc veida
    {
        var allItems = obj.objList; // iegūst visus objektus no ObjectAddManager

        return new List<ItemGroup>  // izveido jaunu sarakstu grupās ar ItemGroup objektiem
        {
            new ItemGroup("Assignments", allItems.OfType<Assignement>()),
            new ItemGroup("Tickets", allItems.OfType<Ticket>()),
            new ItemGroup("IT Support", allItems.OfType<ITSupport>())
        };
    }
}
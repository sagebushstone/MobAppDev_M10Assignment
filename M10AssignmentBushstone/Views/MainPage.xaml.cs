using M10AssignmentBushstone.Models.ViewModels;

namespace M10AssignmentBushstone.Views;

public partial class MainPage : ContentPage
{
	private ContactListViewModel contactListViewModel;
	public MainPage()
	{
		InitializeComponent();
		contactListViewModel = new ContactListViewModel();
		BindingContext = contactListViewModel;
	}

    private void saveButton_Clicked(object sender, EventArgs e)
    {
		var contactList = new ContactListPage();
		contactList.BindingContext = contactListViewModel;
		Navigation.PushAsync(contactList);

    }
}
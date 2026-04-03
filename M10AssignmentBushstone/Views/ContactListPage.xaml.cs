using M10AssignmentBushstone.Models;
using M10AssignmentBushstone.Models.ViewModels;

namespace M10AssignmentBushstone.Views;

public partial class ContactListPage : ContentPage
{
	public ContactListPage()
	{
		InitializeComponent();
	}

    private void Lv_ItemTapped(object sender, ItemTappedEventArgs e)
    {
		var contact = e.Item as Models.Contact;
		var contactDetailViewModel = new ContactDetailViewModel { Contact = contact};
		var contactDetailPage = new ContactDetailPage { BindingContext = contactDetailViewModel };
		Navigation.PushAsync(contactDetailPage);
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PopAsync();
    }
}
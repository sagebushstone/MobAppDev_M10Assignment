using Microsoft.Maui.Controls;

namespace M10AssignmentBushstone.Views;

public partial class ContactDetailPage : ContentPage
{
	public ContactDetailPage()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PopAsync();
    }

    private void editBtn_Clicked(object sender, EventArgs e)
    {
        foreach (var section in contactView.Root)
        {
            foreach (var cell in section)
            {
                if (cell is EntryCell entryCell)
                {
                    entryCell.IsEnabled = true;
                }
            }
        }
    }

    private void saveBtn_Clicked(object sender, EventArgs e)
    {
        foreach (var section in contactView.Root)
        {
            foreach (var cell in section)
            {
                if (cell is EntryCell entryCell)
                {
                    entryCell.IsEnabled = false;
                }
            }
        }
    }
}
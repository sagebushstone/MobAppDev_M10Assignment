using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace M10AssignmentBushstone.Models.ViewModels
{
    partial class ContactListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Contact> allcontacts = new();

        [ObservableProperty]
        private Contact onecontact = new();

        [RelayCommand]
        private void Save()
        {
            Allcontacts.Add(Onecontact);
            Onecontact = new Contact();

        }
    }
}

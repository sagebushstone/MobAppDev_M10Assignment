using CommunityToolkit.Mvvm.ComponentModel;

namespace M10AssignmentBushstone.Models.ViewModels;

partial class ContactDetailViewModel : ObservableObject
{
    [ObservableProperty]
    private Contact contact;
}

using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M10AssignmentBushstone.Models;

public partial class Contact : ObservableObject
{
    [ObservableProperty]
    private string contactName;

    [ObservableProperty]
    private string contactEmail;

    [ObservableProperty]
    private string contactPhone;

    [ObservableProperty]
    private string description;
}

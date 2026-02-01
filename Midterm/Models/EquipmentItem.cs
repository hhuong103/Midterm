using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm.Models
{
    public partial class EquipmentItem : ObservableObject
    {
        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private int quantity = 1;
        [ObservableProperty] private bool isAvailable = true;
    }
}

using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP2LAB1.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private double _brightness = 0.5;
    }
}
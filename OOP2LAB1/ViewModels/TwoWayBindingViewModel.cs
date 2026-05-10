using CommunityToolkit.Mvvm.ComponentModel;
using LocalizationLibrary.Services;

namespace OOP2LAB1.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        public ExternalLibStringProvider Strings => ExternalLibStringProvider.Instance;
        [ObservableProperty]
        private double _brightness = 0.5;
    }
}
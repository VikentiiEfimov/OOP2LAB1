using CommunityToolkit.Mvvm.ComponentModel;
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        public ResxStringProvider Strings => ResxStringProvider.Instance;
        [ObservableProperty]
        private double _brightness = 0.5;
    }
}
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private double _brightness = 0.5;
        public double Brightness
        {
            get => _brightness;
            set { _brightness = value; OnPropertyChanged(); }
        }
    }
}
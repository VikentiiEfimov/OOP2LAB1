using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalizationLibrary.Services;

namespace OOP2LAB1.ViewModels
{
    public partial class OneWayBindingViewModel : ObservableObject
    {
        public ExternalLibStringProvider Strings => ExternalLibStringProvider.Instance;
        [ObservableProperty]
        private int _signalLevel;

        public string SignalText => new string('■', SignalLevel) + new string('□', 5 - SignalLevel);

        partial void OnSignalLevelChanged(int value)
        {
            OnPropertyChanged(nameof(SignalText));
        }

        [RelayCommand]
        private void Increase()
        {
            if (SignalLevel < 5)
                SignalLevel++;
        }

        [RelayCommand]
        private void Decrease()
        {
            if (SignalLevel > 0)
                SignalLevel--;
        }
    }
}
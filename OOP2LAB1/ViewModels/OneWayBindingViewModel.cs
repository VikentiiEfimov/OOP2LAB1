using OOP2LAB1.Core;
using System.Windows.Input;

namespace OOP2LAB1.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase
    {
        private int _signalLevel;
        public int SignalLevel
        {
            get => _signalLevel;
            set { _signalLevel = value; OnPropertyChanged(); OnPropertyChanged(nameof(SignalText)); }
        }
        public string SignalText => new string('■', SignalLevel) + new string('□', 5 - SignalLevel);

        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }

        public OneWayBindingViewModel()
        {
            IncreaseCommand = new RelayCommand(() => { if (SignalLevel < 5) SignalLevel++; });
            DecreaseCommand = new RelayCommand(() => { if (SignalLevel > 0) SignalLevel--; });
        }
    }
}
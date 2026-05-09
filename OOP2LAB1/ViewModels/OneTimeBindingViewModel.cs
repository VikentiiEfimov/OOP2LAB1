using OOP2LAB1.Core;
using System;
using System.Windows.Threading;

namespace OOP2LAB1.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _startupTime = DateTime.Now.ToString("HH:mm:ss");
        public string StartupTime
        {
            get => _startupTime;
            set { _startupTime = value; OnPropertyChanged(); }
        }

        public OneTimeBindingViewModel()
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) => { StartupTime = "Обновлено в VM!"; timer.Stop(); };
            timer.Start();
        }
    }
}
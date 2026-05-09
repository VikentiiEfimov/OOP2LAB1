using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Windows.Threading;

namespace OOP2LAB1.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _startupTime = DateTime.Now.ToString("HH:mm:ss");

        public OneTimeBindingViewModel()
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) => { StartupTime = "Обновлено в VM!"; timer.Stop(); };
            timer.Start();
        }
    }
}
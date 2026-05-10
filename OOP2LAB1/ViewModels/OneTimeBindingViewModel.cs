using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Windows.Threading;
using LocalizationLibrary.Services;

namespace OOP2LAB1.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        public ExternalLibStringProvider Strings => ExternalLibStringProvider.Instance;

        [ObservableProperty]
        private string _startupTime = DateTime.Now.ToString("HH:mm:ss");

        public OneTimeBindingViewModel()
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) =>
            {
                StartupTime = ExternalLibStringProvider.Instance.MsgUpdated;
                timer.Stop();
            };
            timer.Start();
        }
    }
}
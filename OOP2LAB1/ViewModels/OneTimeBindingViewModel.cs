using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Windows.Threading;
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        public ResxStringProvider Strings => ResxStringProvider.Instance;

        [ObservableProperty]
        private string _startupTime = DateTime.Now.ToString("HH:mm:ss");

        public OneTimeBindingViewModel()
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) =>
            {
                StartupTime = ResxStringProvider.Instance.MsgUpdated;
                timer.Stop();
            };
            timer.Start();
        }
    }
}
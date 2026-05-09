using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _userName = "Гость";
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }
    }
}
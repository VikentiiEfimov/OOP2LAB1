using CommunityToolkit.Mvvm.ComponentModel;
using LocalizationLibrary.Services; 

namespace OOP2LAB1.ViewModels
{
    partial class DefaultBindingViewModel : ObservableObject
    {
        public ExternalLibStringProvider Strings => ExternalLibStringProvider.Instance;
        [ObservableProperty]
        private string _userName = string.Empty;
    }

}
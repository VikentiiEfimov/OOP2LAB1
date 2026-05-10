using CommunityToolkit.Mvvm.ComponentModel;
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    partial class DefaultBindingViewModel : ObservableObject
    {
        public ResxStringProvider Strings => ResxStringProvider.Instance;
        [ObservableProperty]
        private string _userName = string.Empty;
    }

}
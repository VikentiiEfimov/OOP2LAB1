using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP2LAB1.ViewModels
{
    partial class DefaultBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userName = string.Empty;
    }
}
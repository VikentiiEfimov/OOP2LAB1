using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP2LAB1.ViewModels
{
    public partial class LanguageViewModel : ObservableObject
    {
        [ObservableProperty] private string _displayName = string.Empty;
        [ObservableProperty] private string _cultureCode = string.Empty;

        public LanguageViewModel(string displayName, string cultureCode)
        {
            DisplayName = displayName;
            CultureCode = cultureCode;
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<LanguageViewModel> _availableLanguages = [];

        [ObservableProperty]
        private LanguageViewModel? _selectedLanguage;

        public ResxStringProvider Strings { get; } = new ResxStringProvider();

        public MainViewModel()
        {
            AvailableLanguages =
            [
                new LanguageViewModel("Русский", "ru-RU"),
                new LanguageViewModel("English", "en-US")
            ];
            SelectedLanguage = AvailableLanguages[0];
        }

        [RelayCommand]
        private void ChangeLanguage()
        {
            if (SelectedLanguage == null) return;
            var culture = new CultureInfo(SelectedLanguage.CultureCode);
            ResxLocalizationService.Instance.CurrentCulture = culture;
        }
    }
}
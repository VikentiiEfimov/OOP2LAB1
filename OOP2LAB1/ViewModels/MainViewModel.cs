using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalizationLibrary.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace OOP2LAB1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<LanguageViewModel> _availableLanguages = [];

        [ObservableProperty]
        private LanguageViewModel? _selectedLanguage;

        public ExternalLibStringProvider Strings { get; } = new ExternalLibStringProvider();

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
            ExternalLibLocalizationService.Instance.CurrentCulture = culture;
        }
    }
}
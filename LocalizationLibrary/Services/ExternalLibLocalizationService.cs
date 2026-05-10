using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace LocalizationLibrary.Services
{
    public class ExternalLibLocalizationService : INotifyPropertyChanged
    {
        private static ExternalLibLocalizationService _instance;
        public static ExternalLibLocalizationService Instance => _instance ??= new ExternalLibLocalizationService();

        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        public event PropertyChangedEventHandler PropertyChanged;

        private ExternalLibLocalizationService()
        {
            _resourceManager = new ResourceManager("LocalizationLibrary.Localization.Resources", typeof(ExternalLibLocalizationService).Assembly);
            _currentCulture = CultureInfo.CurrentUICulture;
        }

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (!Equals(_currentCulture, value))
                {
                    _currentCulture = value;
                    CultureInfo.CurrentUICulture = value;
                    CultureInfo.CurrentCulture = value;
                    OnPropertyChanged(string.Empty);
                }
            }
        }

        public string this[string key] => _resourceManager.GetString(key, _currentCulture) ?? key;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
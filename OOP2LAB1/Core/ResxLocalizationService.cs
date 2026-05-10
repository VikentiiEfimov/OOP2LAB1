using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace OOP2LAB1.Core
{
    public class ResxLocalizationService : INotifyPropertyChanged
    {
        private static ResxLocalizationService _instance;
        public static ResxLocalizationService Instance => _instance ??= new ResxLocalizationService();

        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        public event PropertyChangedEventHandler PropertyChanged;

        private ResxLocalizationService()
        {
            _resourceManager = new ResourceManager("OOP2LAB1.Localization.Resources", typeof(ResxLocalizationService).Assembly);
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
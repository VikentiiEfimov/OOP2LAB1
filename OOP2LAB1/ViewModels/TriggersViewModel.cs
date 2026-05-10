using CommunityToolkit.Mvvm.ComponentModel;
using LocalizationLibrary.Services;

namespace OOP2LAB1.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        public ExternalLibStringProvider Strings => ExternalLibStringProvider.Instance;
        [ObservableProperty]
        private bool _hasEmail;
        [ObservableProperty]
        private bool _hasAcceptedTerms;
    }
}
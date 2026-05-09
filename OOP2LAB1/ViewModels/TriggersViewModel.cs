using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        private bool _hasEmail;
        public bool HasEmail { get => _hasEmail; set { _hasEmail = value; OnPropertyChanged(); } }

        private bool _hasAcceptedTerms;
        public bool HasAcceptedTerms { get => _hasAcceptedTerms; set { _hasAcceptedTerms = value; OnPropertyChanged(); } }
    }
}
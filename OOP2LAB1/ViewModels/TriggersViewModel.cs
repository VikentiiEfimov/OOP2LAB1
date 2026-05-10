using CommunityToolkit.Mvvm.ComponentModel;
using OOP2LAB1.Core;

namespace OOP2LAB1.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        public ResxStringProvider Strings => ResxStringProvider.Instance;
        [ObservableProperty]
        private bool _hasEmail;
        [ObservableProperty]
        private bool _hasAcceptedTerms;
    }
}
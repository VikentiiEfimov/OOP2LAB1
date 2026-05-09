using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP2LAB1.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _hasEmail;
        [ObservableProperty]
        private bool _hasAcceptedTerms;
    }
}
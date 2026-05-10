using System.ComponentModel;

namespace LocalizationLibrary.Services
{
    public class ExternalLibStringProvider : INotifyPropertyChanged
    {
        private static readonly Lazy<ExternalLibStringProvider> _instance = new(() => new ExternalLibStringProvider());
        public static ExternalLibStringProvider Instance => _instance.Value;

        private readonly ExternalLibLocalizationService _loc = ExternalLibLocalizationService.Instance;

        public event PropertyChangedEventHandler PropertyChanged;

        public ExternalLibStringProvider()
        {
            _loc.PropertyChanged += (s, e) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }

        public string AppTitle => _loc["AppTitle"];
        public string TabDefault => _loc["TabDefault"];
        public string TabTwoWay => _loc["TabTwoWay"];
        public string TabOneTime => _loc["TabOneTime"];
        public string TabOneWay => _loc["TabOneWay"];
        public string TabTriggers => _loc["TabTriggers"];

        public string DefaultBinding_Title => _loc["DefaultBinding_Title"];
        public string DefaultBinding_ElementNameTitle => _loc["DefaultBinding_ElementNameTitle"];
        public string DefaultBinding_Placeholder => _loc["DefaultBinding_Placeholder"];
        public string DefaultBinding_GreetingFormat => _loc["DefaultBinding_GreetingFormat"];

        public string OneTimeBinding_Title => _loc["OneTimeBinding_Title"];
        public string OneTimeBinding_Description => _loc["OneTimeBinding_Description"];
        public string OneTimeBinding_ElementTitle => _loc["OneTimeBinding_ElementTitle"];
        public string OneTimeBinding_SourceText => _loc["OneTimeBinding_SourceText"];
        public string OneTimeBinding_Note => _loc["OneTimeBinding_Note"];

        public string OneWayBinding_Title => _loc["OneWayBinding_Title"];
        public string OneWayBinding_Description => _loc["OneWayBinding_Description"];
        public string OneWayBinding_ElementTitle => _loc["OneWayBinding_ElementTitle"];
        public string OneWayBinding_ValueFormat => _loc["OneWayBinding_ValueFormat"];

        public string TwoWayBinding_Title => _loc["TwoWayBinding_Title"];
        public string TwoWayBinding_BrightnessFormat => _loc["TwoWayBinding_BrightnessFormat"];
        public string TwoWayBinding_ElementTitle => _loc["TwoWayBinding_ElementTitle"];
        public string TwoWayBinding_SliderValueFormat => _loc["TwoWayBinding_SliderValueFormat"];

        public string TriggersView_Title => _loc["TriggersView_Title"];
        public string TriggersView_PropertyTriggerLabel => _loc["TriggersView_PropertyTriggerLabel"];
        public string TriggersView_HoverButton => _loc["TriggersView_HoverButton"];
        public string TriggersView_DataTriggerLabel => _loc["TriggersView_DataTriggerLabel"];
        public string TriggersView_EmailCheckBox => _loc["TriggersView_EmailCheckBox"];
        public string TriggersView_DataTriggerInactiveText => _loc["TriggersView_DataTriggerInactiveText"];
        public string TriggersView_DataTriggerActiveText => _loc["TriggersView_DataTriggerActiveText"];
        public string TriggersView_EventTriggerLabel => _loc["TriggersView_EventTriggerLabel"];
        public string TriggersView_ClickButton => _loc["TriggersView_ClickButton"];
        public string TriggersView_MultiTriggerLabel => _loc["TriggersView_MultiTriggerLabel"];
        public string TriggersView_EmailCondition => _loc["TriggersView_EmailCondition"];
        public string TriggersView_TermsCondition => _loc["TriggersView_TermsCondition"];
        public string TriggersView_MultiTriggerInactiveText => _loc["TriggersView_MultiTriggerInactiveText"];
        public string TriggersView_MultiTriggerActiveText => _loc["TriggersView_MultiTriggerActiveText"];

        public string MsgUpdated => _loc["MsgUpdated"];
        public string LanguageLabel => _loc["LanguageLabel"];
    }
}
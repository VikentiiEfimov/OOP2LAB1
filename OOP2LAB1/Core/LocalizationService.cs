using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OOP2LAB1.Core
{
    public static class LocalizationService
    {
        public static void SetCulture(string cultureCode)
        {
            var uri = new Uri($"Localization/Strings.{cultureCode}.xaml", UriKind.Relative);
            var newDict = new ResourceDictionary { Source = uri };

            var merged = Application.Current.Resources.MergedDictionaries;
            var existing = merged.FirstOrDefault(d => d.Source?.OriginalString.Contains("Strings.") == true);

            if (existing != null) merged.Remove(existing);
            merged.Insert(0, newDict);
        }

        public static string GetString(string key) =>
            Application.Current.TryFindResource(key) as string ?? key;
    }
}

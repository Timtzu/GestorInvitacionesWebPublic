using Syncfusion.Blazor;
using System.Collections.Generic;
using System.Resources;

namespace InvitacionesWeb.Client.Controller
{
    public class CustomSyncfusionLocalizer : ISyncfusionStringLocalizer
    {
        // Dictionary to store localized strings for carousel component
        private readonly Dictionary<string, string> _localization = new Dictionary<string, string>
        {
            { "SfCarousel.Previous", "Anterior" },
            { "SfCarousel.Next", "Siguiente" },
            { "SfCarousel.Play", "Reproducir" },
            { "SfCarousel.Pause", "Pausar" },
            { "SfCarousel.NoItems", "No hay elementos para mostrar" }
        };

        public string this[string name]
        {
            get
            {
                // Return localized string if found, otherwise return the key itself
                return _localization.TryGetValue(name, out var value) ? value : name;
            }
        }

        public ResourceManager ResourceManager => null; // Return null if no resource file is used

        public string GetText(string key)
        {
            // Return localized string if found in dictionary, otherwise return the key
            return _localization.TryGetValue(key, out var value) ? value : key;
        }
    }
}
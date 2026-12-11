using System.Globalization;
using System.Windows;

namespace UrbanStylePOS;

public partial class App : Application
{
    public App()
    {
        // uzbek format: "89 000" for money and "12-dekabr" for dates
        var culture = new CultureInfo("uz-Latn-UZ");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}

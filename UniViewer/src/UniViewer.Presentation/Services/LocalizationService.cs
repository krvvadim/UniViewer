using System.Globalization;
using UniViewer.Presentation.Resources.Strings;

namespace UniViewer.Presentation.Services;

public sealed class LocalizationService : ILocalizationService
{
    public const string LanguageSystem = "system";
    public const string LanguageEnglish = "en";
    public const string LanguageUkrainian = "uk";

    private const string PreferenceKey = "AppLanguage";

    public string CurrentLanguage => Preferences.Default.Get(PreferenceKey, LanguageSystem);

    public IReadOnlyList<string> SupportedLanguages { get; } =
        [LanguageSystem, LanguageEnglish, LanguageUkrainian];

    public void SetLanguage(string language)
    {
        Preferences.Default.Set(PreferenceKey, language);
        Apply();
    }

    public void Apply()
    {
        var culture = ResolveCulture(CurrentLanguage);
        AppResources.Culture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    private static CultureInfo ResolveCulture(string language) => language switch
    {
        LanguageEnglish => new CultureInfo("en"),
        LanguageUkrainian => new CultureInfo("uk"),
        _ => CultureInfo.InstalledUICulture,
    };
}

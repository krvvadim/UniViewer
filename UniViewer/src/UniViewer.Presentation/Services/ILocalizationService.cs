namespace UniViewer.Presentation.Services;

public interface ILocalizationService
{
    string CurrentLanguage { get; }

    IReadOnlyList<string> SupportedLanguages { get; }

    void SetLanguage(string language);

    void Apply();
}

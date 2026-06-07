using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Infrastructure.Persistence;
using UniViewer.Presentation.Resources.Strings;
using UniViewer.Presentation.Services;

namespace UniViewer.Presentation.ViewModels;

public sealed record LanguageOption(string Code, string DisplayName);

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly UniViewerDbContext _dbContext;
    private readonly ILocalizationService _localization;

    private const string ThemeKey = "AppTheme";
    private const string ThemeLight = "Light";
    private const string ThemeDark = "Dark";
    private const string ThemeSystem = "System";

    private bool _suppressLanguageChange;

    [ObservableProperty]
    private string _selectedTheme;

    [ObservableProperty]
    private LanguageOption _selectedLanguage;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _statusMessage;

    public IReadOnlyList<string> ThemeOptions { get; } = [ThemeLight, ThemeDark, ThemeSystem];

    public IReadOnlyList<LanguageOption> LanguageOptions { get; }

    public SettingsViewModel(UniViewerDbContext dbContext, ILocalizationService localization)
    {
        _dbContext = dbContext;
        _localization = localization;
        _selectedTheme = Preferences.Default.Get(ThemeKey, ThemeSystem);

        LanguageOptions =
        [
            new LanguageOption(LocalizationService.LanguageSystem, AppResources.LanguageSystem),
            new LanguageOption(LocalizationService.LanguageEnglish, AppResources.LanguageEnglish),
            new LanguageOption(LocalizationService.LanguageUkrainian, AppResources.LanguageUkrainian),
        ];

        _suppressLanguageChange = true;
        _selectedLanguage = LanguageOptions.FirstOrDefault(o => o.Code == localization.CurrentLanguage)
                            ?? LanguageOptions[0];
        _suppressLanguageChange = false;
    }

    partial void OnSelectedThemeChanged(string value)
    {
        Preferences.Default.Set(ThemeKey, value);
        Microsoft.Maui.Controls.Application.Current!.UserAppTheme = value switch
        {
            ThemeLight => AppTheme.Light,
            ThemeDark => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
    }

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        if (_suppressLanguageChange) return;
        if (value is null || value.Code == _localization.CurrentLanguage) return;

        _localization.SetLanguage(value.Code);
        _ = RecreateUiAsync();
    }

    private static async Task RecreateUiAsync()
    {
        // Small delay so the Picker close animation has time to finish;
        // otherwise replacing Window.Page swallows it and produces a flash.
        await Task.Delay(50);

        var windows = Microsoft.Maui.Controls.Application.Current?.Windows;
        if (windows is not null && windows.Count > 0)
            windows[0].Page = new AppShell();
    }

    [RelayCommand]
    private async Task ClearCacheAsync(CancellationToken ct)
    {
        IsBusy = true;
        StatusMessage = null;
        try
        {
            var convertedDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "UniViewer", "converted");

            if (Directory.Exists(convertedDir))
            {
                foreach (var file in Directory.GetFiles(convertedDir))
                    File.Delete(file);
            }

            await _dbContext.Connection.DeleteAllAsync<UniViewer.Infrastructure.Persistence.DataModels.ConversionCacheRecord>();

            StatusMessage = AppResources.CacheCleared;
        }
        catch (InvalidOperationException) { }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ClearHistoryAsync(CancellationToken ct)
    {
        bool confirmed = await Shell.Current.DisplayAlertAsync(
            AppResources.ClearHistory,
            AppResources.ClearHistoryConfirm,
            AppResources.Confirm,
            AppResources.Cancel);

        if (!confirmed) return;

        IsBusy = true;
        try
        {
            await _dbContext.Connection.DeleteAllAsync<UniViewer.Infrastructure.Persistence.DataModels.HistoryEntryRecord>();
        }
        catch (InvalidOperationException) { }
        finally
        {
            IsBusy = false;
        }
    }
}

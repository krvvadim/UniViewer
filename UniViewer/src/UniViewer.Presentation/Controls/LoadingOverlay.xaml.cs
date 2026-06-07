namespace UniViewer.Presentation.Controls;

public partial class LoadingOverlay : ContentView
{
    public static readonly BindableProperty FileNameProperty =
        BindableProperty.Create(nameof(FileName), typeof(string), typeof(LoadingOverlay), default(string),
            propertyChanged: OnFileNameChanged);

    public string? FileName
    {
        get => (string?)GetValue(FileNameProperty);
        set => SetValue(FileNameProperty, value);
    }

    public LoadingOverlay()
    {
        InitializeComponent();
    }

    private static void OnFileNameChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not LoadingOverlay overlay)
            return;

        var name = newValue as string;
        overlay.FileNameLabel.Text = name;
        overlay.FileNameLabel.IsVisible = !string.IsNullOrEmpty(name);
    }
}

using System.Windows;
using System.Windows.Controls;
using PhoenixImage.Services;

namespace PhoenixImage.Views;

public partial class SettingsView : UserControl
{
    private readonly SettingsService _settings = new();

    public SettingsView()
    {
        InitializeComponent();
        _settings.Load();
        LoadToUi();
    }

    private void LoadToUi()
    {
        var s = _settings.Current;
        BackendUrlBox.Text = s.BackendUrl;
        DefaultWidthBox.Text = s.DefaultWidth.ToString();
        DefaultHeightBox.Text = s.DefaultHeight.ToString();
        StepsQualityBox.Text = s.DefaultStepsQuality.ToString();
        StepsFastBox.Text = s.DefaultStepsFast.ToString();
        GuidanceQualityBox.Text = s.DefaultGuidanceQuality.ToString("F1");
        GuidanceFastBox.Text = s.DefaultGuidanceFast.ToString("F1");
        LanguageBox.Text = s.Language;
        SaveStatus.Text = "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var s = _settings.Current;
            s.BackendUrl = BackendUrlBox.Text?.Trim() ?? "http://127.0.0.1:8000";

            if (int.TryParse(DefaultWidthBox.Text, out int w)) s.DefaultWidth = w;
            if (int.TryParse(DefaultHeightBox.Text, out int h)) s.DefaultHeight = h;
            if (int.TryParse(StepsQualityBox.Text, out int sq)) s.DefaultStepsQuality = sq;
            if (int.TryParse(StepsFastBox.Text, out int sf)) s.DefaultStepsFast = sf;
            if (double.TryParse(GuidanceQualityBox.Text, out double gq)) s.DefaultGuidanceQuality = gq;
            if (double.TryParse(GuidanceFastBox.Text, out double gf)) s.DefaultGuidanceFast = gf;

            s.Language = LanguageBox.Text?.Trim() ?? "fa";

            _settings.Save();
            SaveStatus.Text = "Settings saved successfully.";
        }
        catch (Exception ex)
        {
            SaveStatus.Text = $"Failed to save: {ex.Message}";
        }
    }

    private void Reload_Click(object sender, RoutedEventArgs e)
    {
        _settings.Load();
        LoadToUi();
        SaveStatus.Text = "Settings reloaded from disk.";
    }
}

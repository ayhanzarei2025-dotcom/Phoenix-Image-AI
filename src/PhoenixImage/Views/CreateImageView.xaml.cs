using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using PhoenixImage.Services;

namespace PhoenixImage.Views;

public partial class CreateImageView : UserControl
{
    private readonly BackendApiClient _api = new();
    private readonly HistoryService _history = new();
    private bool _isGenerating;

    public CreateImageView()
    {
        InitializeComponent();
        EngineCombo.SelectionChanged += EngineCombo_SelectionChanged;
    }

    private void EngineCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (EngineCombo.SelectedItem is ComboBoxItem item && item.Tag is string engine)
        {
            if (engine == "phoenix_fast")
            {
                StepsBox.Text = "4";
                GuidanceBox.Text = "0.0";
            }
            else
            {
                StepsBox.Text = "25";
                GuidanceBox.Text = "7.0";
            }
        }
    }

    private async void Generate_Click(object sender, RoutedEventArgs e)
    {
        if (_isGenerating) return;

        var prompt = PromptBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(prompt))
        {
            StatusText.Text = "Prompt cannot be empty.";
            return;
        }

        if (!int.TryParse(WidthBox.Text, out int width) || width < 256 || width > 1024 || width % 8 != 0)
        {
            StatusText.Text = "Width must be 256–1024 and multiple of 8.";
            return;
        }
        if (!int.TryParse(HeightBox.Text, out int height) || height < 256 || height > 1024 || height % 8 != 0)
        {
            StatusText.Text = "Height must be 256–1024 and multiple of 8.";
            return;
        }
        if (!int.TryParse(StepsBox.Text, out int steps) || steps < 1 || steps > 50)
        {
            StatusText.Text = "Steps must be between 1 and 50.";
            return;
        }
        if (!double.TryParse(GuidanceBox.Text, out double guidance))
        {
            StatusText.Text = "Invalid guidance scale.";
            return;
        }

        int? seed = null;
        if (!string.IsNullOrWhiteSpace(SeedBox.Text))
        {
            if (int.TryParse(SeedBox.Text, out int s))
                seed = s;
            else
            {
                StatusText.Text = "Invalid seed.";
                return;
            }
        }

        var engine = (EngineCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "phoenix_quality";

        _isGenerating = true;
        GenerateButton.IsEnabled = false;
        StatusText.Text = "Generating… please wait. This may take a while depending on your GPU.";
        PreviewPlaceholder.Visibility = Visibility.Visible;
        PreviewImage.Source = null;

        try
        {
            var request = new GenerateRequestDto(
                Prompt: prompt,
                NegativePrompt: NegativeBox.Text ?? "",
                Engine: engine,
                Width: width,
                Height: height,
                Steps: steps,
                GuidanceScale: guidance,
                Seed: seed
            );

            var result = await _api.GenerateAsync(request);

            if (result == null)
            {
                StatusText.Text = "No response from backend. Is the backend running on 127.0.0.1:8000?";
                return;
            }

            if (!result.Success)
            {
                StatusText.Text = $"Error: {result.Error}";
                return;
            }

            // Show image
            if (!string.IsNullOrEmpty(result.ImagePath) && File.Exists(result.ImagePath))
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(result.ImagePath);
                bitmap.EndInit();
                PreviewImage.Source = bitmap;
                PreviewPlaceholder.Visibility = Visibility.Collapsed;

                // Save to history
                _history.Add(new HistoryItem
                {
                    CreatedAt = DateTime.Now,
                    Prompt = prompt,
                    NegativePrompt = NegativeBox.Text ?? "",
                    Engine = result.Engine ?? engine,
                    Width = result.Width ?? width,
                    Height = result.Height ?? height,
                    Steps = result.Steps ?? steps,
                    Guidance = result.GuidanceScale ?? guidance,
                    Seed = result.Seed ?? 0,
                    ImagePath = result.ImagePath
                });

                StatusText.Text = $"Done in {result.ElapsedSeconds:F1}s  •  Seed: {result.Seed}  •  Saved: {Path.GetFileName(result.ImagePath)}";
            }
            else
            {
                StatusText.Text = "Generation succeeded but image file was not found.";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Failed: {ex.Message}";
        }
        finally
        {
            _isGenerating = false;
            GenerateButton.IsEnabled = true;
        }
    }
}

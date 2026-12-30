using System.Windows;
using System.Windows.Controls;
using PhoenixImage.Services;

namespace PhoenixImage.Views;

public partial class ModelManagerView : UserControl
{
    private readonly BackendApiClient _api = new();

    public ModelManagerView()
    {
        InitializeComponent();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Checking backend and models…";

        var health = await _api.GetHealthAsync();
        if (health == null)
        {
            StatusText.Text = "Backend is not reachable. Start it with scripts/start-backend.ps1 first.";
            QualityStatus.Text = "Status: Backend offline";
            FastStatus.Text = "Status: Backend offline";
            return;
        }

        StatusText.Text = $"Backend OK  •  Device: {health.Device}  •  CUDA: {health.CudaAvailable}  •  GPU: {health.GpuName ?? "N/A"}  •  Loaded: {health.LoadedEngine ?? "none"}";

        var models = await _api.GetModelsAsync();
        if (models?.Models == null)
        {
            QualityStatus.Text = "Could not retrieve model list";
            FastStatus.Text = "Could not retrieve model list";
            return;
        }

        foreach (var m in models.Models)
        {
            var status = m.Valid ? "Valid snapshot found" : m.ValidationMessage;
            if (m.Loaded) status += "  •  LOADED";

            if (m.Engine == "phoenix_quality")
            {
                QualityPath.Text = $"Path: {m.Path}";
                QualityStatus.Text = $"Status: {status}";
            }
            else if (m.Engine == "phoenix_fast")
            {
                FastPath.Text = $"Path: {m.Path}";
                FastStatus.Text = $"Status: {status}";
            }
        }
    }
}

using System.Windows;
using System.Windows.Controls;
using PhoenixImage.Services;

namespace PhoenixImage.Views;

public partial class HardwareMonitorView : UserControl
{
    private readonly BackendApiClient _api = new();

    public HardwareMonitorView()
    {
        InitializeComponent();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        OverallStatus.Text = "Querying backend…";

        var health = await _api.GetHealthAsync();
        if (health == null)
        {
            OverallStatus.Text = "Backend is offline. Start it with scripts/start-backend.ps1";
            BackendStatus.Text = "Status: Offline";
            BackendUptime.Text = "Uptime: —";
            BackendVersions.Text = "Versions: —";
            GpuName.Text = "GPU: Unavailable";
            CudaStatus.Text = "CUDA Available: Unavailable";
            DeviceStatus.Text = "Device: Unavailable";
            LoadedEngine.Text = "Engine: —";
            return;
        }

        OverallStatus.Text = "Backend is online and responding.";

        BackendStatus.Text = $"Status: {health.Status}";
        BackendUptime.Text = $"Uptime: {health.UptimeSeconds:F0} seconds";
        BackendVersions.Text = $"Torch: {health.TorchVersion ?? "?"}  |  Diffusers: {health.DiffusersVersion ?? "?"}";

        GpuName.Text = $"GPU: {health.GpuName ?? "Not detected"}";
        CudaStatus.Text = $"CUDA Available: {health.CudaAvailable}";
        DeviceStatus.Text = $"Device: {health.Device}";

        LoadedEngine.Text = $"Engine: {health.LoadedEngine ?? "none"}";
    }
}

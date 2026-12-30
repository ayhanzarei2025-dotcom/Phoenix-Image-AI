using System.Windows;
using System.Windows.Controls;

namespace PhoenixImage;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Default page
        NavigateTo("Dashboard");
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            NavigateTo(tag);
        }
    }

    private void NavigateTo(string page)
    {
        // Placeholder content until full Views are implemented
        var panel = new StackPanel { Margin = new Thickness(0) };

        var title = new TextBlock
        {
            Text = page,
            FontSize = 28,
            FontWeight = FontWeights.SemiBold,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextPrimary"),
            Margin = new Thickness(0, 0, 0, 12)
        };

        var subtitle = new TextBlock
        {
            Text = page switch
            {
                "Dashboard" => "Welcome to Phoenix Image — Offline local AI image generation.",
                "Create" => "Generate images with Phoenix Quality or Phoenix Fast engines.",
                "Gallery" => "Browse previously generated images.",
                "History" => "Full generation history with metadata.",
                "Models" => "Manage and validate local model snapshots.",
                "Hardware" => "System and GPU diagnostics.",
                "Settings" => "Application and generation preferences.",
                "About" => "Phoenix Image  ·  Personal Edition  ·  Creator: آیهان زارعی پور گلشنی زاد",
                _ => ""
            },
            FontSize = 14,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary"),
            TextWrapping = TextWrapping.Wrap
        };

        panel.Children.Add(title);
        panel.Children.Add(subtitle);

        if (page == "About")
        {
            var extra = new TextBlock
            {
                Text = "\nVersion 0.1.0\nOffline-first / Local AI\nSource code: MIT License\nModel weights: separate licenses (see docs/MODEL-LICENSES.md)",
                FontSize = 13,
                Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary"),
                Margin = new Thickness(0, 16, 0, 0)
            };
            panel.Children.Add(extra);
        }

        ContentArea.Content = panel;
    }
}

using System.Windows;
using System.Windows.Controls;
using PhoenixImage.Views;

namespace PhoenixImage;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
        ContentArea.Content = page switch
        {
            "Create" => new CreateImageView(),
            "Models" => new ModelManagerView(),
            "About" => CreateAboutView(),
            "Dashboard" => CreateSimpleView("Dashboard", "Welcome to Phoenix Image — Offline local AI image generation.\n\n1. Start the backend (scripts/start-backend.ps1)\n2. Place models in models/sdxl-base and models/sdxl-turbo\n3. Go to Create Image and generate."),
            "Gallery" => CreateSimpleView("Gallery", "Gallery will list images from the outputs folder and history database.\nFull thumbnail grid will be added next."),
            "History" => CreateSimpleView("History", "All generations are saved in a local SQLite database.\nA full list view with search and delete will be completed soon."),
            "Hardware" => CreateSimpleView("Hardware Monitor", "Live GPU / CUDA / Backend status is available via the /health endpoint.\nOpen Model Manager and click Refresh to see current device info."),
            "Settings" => CreateSimpleView("Settings", "Settings (Backend URL, default resolution, paths) are stored in %AppData%\\PhoenixImage\\settings.json"),
            _ => CreateSimpleView(page, "")
        };
    }

    private UIElement CreateSimpleView(string title, string body)
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 28,
            FontWeight = FontWeights.SemiBold,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextPrimary"),
            Margin = new Thickness(0, 0, 0, 12)
        });
        panel.Children.Add(new TextBlock
        {
            Text = body,
            FontSize = 14,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary"),
            TextWrapping = TextWrapping.Wrap
        });
        return panel;
    }

    private UIElement CreateAboutView()
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock
        {
            Text = "Phoenix Image",
            FontSize = 32,
            FontWeight = FontWeights.Bold,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushAccentGold")
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Personal Edition  •  Version 0.1.0",
            FontSize = 16,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextPrimary"),
            Margin = new Thickness(0, 4, 0, 16)
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Offline-first / Local AI image generation for Windows 11",
            FontSize = 14,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary"),
            Margin = new Thickness(0, 0, 0, 24)
        });
        panel.Children.Add(new TextBlock
        {
            Text = "سازنده: آیهان زارعی پور گلشنی زاد",
            FontSize = 15,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextPrimary")
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Creator: Ayhan Zarei Pour Golshani Zad",
            FontSize = 14,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary"),
            Margin = new Thickness(0, 4, 0, 24)
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Source code: MIT License\nModel weights: separate licenses (Stability AI / Hugging Face)\nSee docs/MODEL-LICENSES.md",
            FontSize = 13,
            Foreground = (System.Windows.Media.Brush)FindResource("BrushTextSecondary")
        });
        return panel;
    }
}

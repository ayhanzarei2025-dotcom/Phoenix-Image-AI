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
            "About" => CreateAboutView(),
            "Dashboard" => CreateSimpleView("Dashboard", "Welcome to Phoenix Image — Offline local AI image generation.\n\nUse the sidebar to create images, manage models, and view your gallery."),
            "Gallery" => CreateSimpleView("Gallery", "Gallery will show generated images from the outputs folder and history.\n(Full grid view coming in next iteration)"),
            "History" => CreateSimpleView("History", "Generation history is stored in SQLite and will be displayed here."),
            "Models" => CreateSimpleView("Model Manager", "Check local model paths, validate snapshots, and see which engine is loaded.\n\nPlace models in:\n• models/sdxl-base/\n• models/sdxl-turbo/"),
            "Hardware" => CreateSimpleView("Hardware Monitor", "GPU / CUDA / Backend status will be shown here (from /health endpoint)."),
            "Settings" => CreateSimpleView("Settings", "Backend URL, default resolution, paths, and language settings."),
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

using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace PhoenixImage.Views;

public partial class GalleryView : UserControl
{
    public class GalleryItem
    {
        public string FileName { get; set; } = "";
        public string FullPath { get; set; } = "";
        public string Created { get; set; } = "";
        public BitmapImage? Thumbnail { get; set; }
    }

    public GalleryView()
    {
        InitializeComponent();
        LoadGallery();
    }

    private void LoadGallery()
    {
        var items = new List<GalleryItem>();
        var outputs = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "outputs");
        // Also try relative from project and AppData style
        var candidates = new[]
        {
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "outputs")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "outputs")),
            Path.GetFullPath("outputs")
        };

        string? folder = null;
        foreach (var c in candidates)
        {
            if (Directory.Exists(c))
            {
                folder = c;
                break;
            }
        }

        if (folder == null)
        {
            CountText.Text = "outputs folder not found";
            GalleryItems.ItemsSource = items;
            return;
        }

        var files = Directory.GetFiles(folder, "*.png")
            .OrderByDescending(f => File.GetCreationTime(f))
            .Take(100);

        foreach (var file in files)
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(file);
                bmp.DecodePixelWidth = 200;
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();

                items.Add(new GalleryItem
                {
                    FileName = Path.GetFileName(file),
                    FullPath = file,
                    Created = File.GetCreationTime(file).ToString("yyyy-MM-dd HH:mm"),
                    Thumbnail = bmp
                });
            }
            catch { /* skip broken images */ }
        }

        GalleryItems.ItemsSource = items;
        CountText.Text = $"{items.Count} images";
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadGallery();
    }
}

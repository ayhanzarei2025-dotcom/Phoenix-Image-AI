using System.Windows;
using System.Windows.Controls;
using PhoenixImage.Services;

namespace PhoenixImage.Views;

public partial class HistoryView : UserControl
{
    private readonly HistoryService _history = new();

    public HistoryView()
    {
        InitializeComponent();
        LoadHistory();
    }

    private void LoadHistory()
    {
        HistoryList.ItemsSource = _history.GetAll();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadHistory();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long id)
        {
            var result = MessageBox.Show("Delete this history record?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _history.Delete(id);
                LoadHistory();
            }
        }
    }
}

using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace MarkdownVaultViewer.App.Controls;

public class ExportDialog : Window
{
    private readonly ComboBox _formatComboBox;
    private readonly TextBox _outputPathBox;
    private readonly CheckBox _includeBacklinks;
    
    public ExportDialog()
    {
        Title = "Export Vault";
        Width = 400;
        Height = 300;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        
        // Format Selection
        var formatLabel = new TextBlock
        {
            Text = "Export Format:",
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(10, 10, 10, 5)
        };
        grid.Children.Add(formatLabel);
        Grid.SetRow(formatLabel, 0);
        
        _formatComboBox = new ComboBox
        {
            Margin = new Thickness(10, 5, 10, 10),
            ItemsSource = new[] { "HTML", "PDF", "Markdown Bundle", "JSON" }
        };
        _formatComboBox.SelectedIndex = 0;
        grid.Children.Add(_formatComboBox);
        Grid.SetRow(_formatComboBox, 1);
        
        // Output Path
        var pathLabel = new TextBlock
        {
            Text = "Output Path:",
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(10, 10, 10, 5)
        };
        grid.Children.Add(pathLabel);
        Grid.SetRow(pathLabel, 2);
        
        var pathGrid = new Grid();
        pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        
        _outputPathBox = new TextBox
        {
            Margin = new Thickness(10, 5, 5, 10),
            Padding = new Thickness(5, 5, 5, 5)
        };
        pathGrid.Children.Add(_outputPathBox);
        Grid.SetColumn(_outputPathBox, 0);
        
        var browseButton = new Button
        {
            Content = "Browse",
            Margin = new Thickness(5, 5, 10, 10),
            Padding = new Thickness(10, 5, 10, 5)
        };
        browseButton.Click += BrowseButton_Click;
        pathGrid.Children.Add(browseButton);
        Grid.SetColumn(browseButton, 1);
        
        grid.Children.Add(pathGrid);
        Grid.SetRow(pathGrid, 3);
        
        // Options
        _includeBacklinks = new CheckBox
        {
            Content = "Include Backlinks",
            Margin = new Thickness(10, 10, 10, 5),
            IsChecked = true
        };
        grid.Children.Add(_includeBacklinks);
        Grid.SetRow(_includeBacklinks, 4);
        
        // Buttons
        var buttonPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(10, 10, 10, 10)
        };
        
        var exportButton = new Button
        {
            Content = "Export",
            Padding = new Thickness(20, 5, 20, 5),
            Margin = new Thickness(5, 5, 5, 5),
            Background = new SolidColorBrush(Color.FromRgb(102, 126, 234)),
            Foreground = Brushes.White
        };
        exportButton.Click += ExportButton_Click;
        buttonPanel.Children.Add(exportButton);
        
        var cancelButton = new Button
        {
            Content = "Cancel",
            Padding = new Thickness(20, 5, 20, 5),
            Margin = new Thickness(5, 5, 5, 5)
        };
        cancelButton.Click += (s, e) => DialogResult = false;
        buttonPanel.Children.Add(cancelButton);
        
        grid.Children.Add(buttonPanel);
        Grid.SetRow(buttonPanel, 5);
        
        Content = grid;
    }
    
    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog();
        dialog.Filter = GetFilter();
        
        if (dialog.ShowDialog() == true)
        {
            _outputPathBox.Text = dialog.FileName;
        }
    }
    
    private string GetFilter()
    {
        return _formatComboBox.SelectedIndex == 0 ? "HTML Files|*.html"
            : _formatComboBox.SelectedIndex == 1 ? "PDF Files|*.pdf"
            : _formatComboBox.SelectedIndex == 2 ? "ZIP Files|*.zip"
            : "JSON Files|*.json";
    }
    
    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_outputPathBox.Text))
        {
            MessageBox.Show("Please select output path", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        
        DialogResult = true;
    }
    
    public string ExportFormat => _formatComboBox.SelectedItem?.ToString() ?? "HTML";
    public string OutputPath => _outputPathBox.Text;
    public bool IncludeBacklinks => _includeBacklinks.IsChecked ?? true;
}
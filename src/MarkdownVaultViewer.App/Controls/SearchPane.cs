using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using MarkdownVaultViewer.Infrastructure.Search;

namespace MarkdownVaultViewer.App.Controls;

public class SearchPane : UserControl
{
    private readonly TextBox _searchBox;
    private readonly ListBox _resultsList;
    private readonly ProgressBar _progressBar;
    
    public SearchPane()
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        
        // Header
        var header = new TextBlock
        {
            Text = "Search",
            FontSize = 14,
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(10),
            Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
        };
        grid.Children.Add(header);
        Grid.SetRow(header, 0);
        
        // Search Box
        var searchGrid = new Grid();
        searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        
        _searchBox = new TextBox
        {
            Padding = new Thickness(10),
            FontSize = 14,
            Margin = new Thickness(10, 5, 10, 5)
        };
        _searchBox.KeyUp += SearchBox_KeyUp;
        searchGrid.Children.Add(_searchBox);
        Grid.SetColumn(_searchBox, 0);
        
        var searchButton = new Button
        {
            Content = "🔍",
            Padding = new Thickness(10),
            Margin = new Thickness(5, 5, 10, 5),
            Background = new SolidColorBrush(Color.FromRgb(102, 126, 234)),
            Foreground = Brushes.White
        };
        searchGrid.Children.Add(searchButton);
        Grid.SetColumn(searchButton, 1);
        
        grid.Children.Add(searchGrid);
        Grid.SetRow(searchGrid, 1);
        
        // Progress Bar
        _progressBar = new ProgressBar
        {
            Height = 5,
            Margin = new Thickness(10, 0, 10, 5),
            Background = new SolidColorBrush(Color.FromRgb(200, 200, 200))
        };
        grid.Children.Add(_progressBar);
        Grid.SetRow(_progressBar, 1);
        
        // Results List
        _resultsList = new ListBox
        {
            Background = Brushes.White,
            BorderThickness = new Thickness(0)
        };
        
        var itemTemplate = CreateResultTemplate();
        _resultsList.ItemTemplate = itemTemplate;
        
        grid.Children.Add(_resultsList);
        Grid.SetRow(_resultsList, 2);
        
        Content = grid;
    }
    
    private DataTemplate CreateResultTemplate()
    {
        var template = new DataTemplate();
        
        var factory = new FrameworkElementFactory(typeof(Grid));
        factory.SetValue(Grid.MarginProperty, new Thickness(5));
        
        var titleFactory = new FrameworkElementFactory(typeof(TextBlock));
        titleFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Title"));
        titleFactory.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        titleFactory.SetValue(TextBlock.MarginProperty, new Thickness(0, 0, 0, 5));
        
        var snippetFactory = new FrameworkElementFactory(typeof(TextBlock));
        snippetFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Snippet"));
        snippetFactory.SetValue(TextBlock.FontSizeProperty, 12.0);
        snippetFactory.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(100, 100, 100)));
        snippetFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        
        factory.AppendChild(titleFactory);
        factory.AppendChild(snippetFactory);
        
        template.VisualTree = factory;
        return template;
    }
    
    private void SearchBox_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            // Trigger search
        }
    }
    
    public void SetResults(List<SearchResult> results)
    {
        _resultsList.ItemsSource = results;
    }
    
    public void SetProgress(int percent)
    {
        _progressBar.Value = percent;
    }
}
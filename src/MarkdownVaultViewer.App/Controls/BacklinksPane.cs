using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MarkdownVaultViewer.App.ViewModels;
using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.App.Controls;

public class BacklinksPane : UserControl
{
    private readonly BacklinksViewModel _viewModel;
    private readonly ListBox _backlinksList;
    
    public BacklinksPane(BacklinksViewModel viewModel)
    {
        _viewModel = viewModel;
        
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        
        // Header
        var header = new TextBlock
        {
            Text = "Backlinks",
            FontSize = 14,
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(10),
            Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
        };
        grid.Children.Add(header);
        Grid.SetRow(header, 0);
        
        // Count
        var countText = new TextBlock
        {
            Padding = new Thickness(10, 5, 10, 5),
            Foreground = new SolidColorBrush(Color.FromRgb(100, 100, 100))
        };
        countText.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("BacklinksCount") { StringFormat = "{0} backlinks" });
        grid.Children.Add(countText);
        Grid.SetRow(countText, 1);
        
        // List
        _backlinksList = new ListBox
        {
            Background = Brushes.White,
            BorderThickness = new Thickness(0)
        };
        
        var itemTemplate = CreateItemTemplate();
        _backlinksList.ItemTemplate = itemTemplate;
        
        grid.Children.Add(_backlinksList);
        Grid.SetRow(_backlinksList, 2);
        
        Content = grid;
        
        _backlinksList.DataContext = _viewModel;
        _backlinksList.SetBinding(ListBox.ItemsSourceProperty, new System.Windows.Data.Binding("Backlinks"));
    }
    
    private DataTemplate CreateItemTemplate()
    {
        var template = new DataTemplate();
        
        var factory = new FrameworkElementFactory(typeof(Grid));
        factory.SetValue(Grid.MarginProperty, new Thickness(5));
        
        var titleFactory = new FrameworkElementFactory(typeof(TextBlock));
        titleFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("SourceNote.Title"));
        titleFactory.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        titleFactory.SetValue(TextBlock.MarginProperty, new Thickness(0, 0, 0, 5));
        
        var previewFactory = new FrameworkElementFactory(typeof(TextBlock));
        previewFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Preview"));
        previewFactory.SetValue(TextBlock.FontSizeProperty, 12.0);
        previewFactory.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(100, 100, 100)));
        previewFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        
        factory.AppendChild(titleFactory);
        factory.AppendChild(previewFactory);
        
        template.VisualTree = factory;
        return template;
    }
    
    public async void UpdateBacklinks(string pageName)
    {
        await _viewModel.LoadBacklinksAsync(pageName);
    }
}
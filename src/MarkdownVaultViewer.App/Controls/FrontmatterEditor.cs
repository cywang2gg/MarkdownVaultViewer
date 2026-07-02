using System.Windows.Controls;
using System.Windows.Media;
using YamlDotNet.Serialization;
using System.Windows;
using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.App.Controls;

public class FrontmatterEditor : UserControl
{
    private readonly Grid _grid;
    private readonly Dictionary<string, TextBox> _propertyEditors = new();
    
    public FrontmatterEditor()
    {
        _grid = new Grid();
        _grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        _grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        
        // Header
        var header = new TextBlock
        {
            Text = "Properties (YAML Frontmatter)",
            FontSize = 14,
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(10),
            Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
        };
        _grid.Children.Add(header);
        Grid.SetRow(header, 0);
        
        Content = _grid;
    }
    
    public void LoadFrontmatter(FrontMatter frontmatter)
    {
        // Clear existing editors
        _propertyEditors.Clear();
        _grid.Children.Clear();
        _grid.Children.Add(_grid.Children[0]); // Keep header
        
        // Add property editors
        var row = 1;
        foreach (var prop in frontmatter.Properties)
        {
            var label = new TextBlock
            {
                Text = prop.Key,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(10, 5, 10, 5)
            };
            _grid.Children.Add(label);
            Grid.SetRow(label, row);
            
            var textBox = new TextBox
            {
                Text = prop.Value?.ToString() ?? "",
                Margin = new Thickness(10, 5, 10, 5),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12
            };
            _grid.Children.Add(textBox);
            Grid.SetRow(textBox, row + 1);
            
            _propertyEditors[prop.Key] = textBox;
            
            row += 2;
        }
        
        // Add new property button
        var addButton = new Button
        {
            Content = "Add Property",
            Margin = new Thickness(10),
            Background = new SolidColorBrush(Color.FromRgb(102, 126, 234)),
            Foreground = Brushes.White
        };
        addButton.Click += AddProperty_Click;
        _grid.Children.Add(addButton);
        Grid.SetRow(addButton, row);
    }
    
    private void AddProperty_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Add new property dialog
    }
    
    public FrontMatter GetFrontmatter()
    {
        var frontmatter = new FrontMatter();
        
        foreach (var editor in _propertyEditors)
        {
            frontmatter.SetProperty(editor.Key, editor.Value.Text);
        }
        
        return frontmatter;
    }
}
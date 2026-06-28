using System.Windows;
using System.Windows.Controls;
using MarkdownVaultViewer.App.ViewModels;

namespace MarkdownVaultViewer.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;
    
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
    }
    
    private void FileTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is TreeViewItem item && item.Tag is string filePath)
        {
            _viewModel.OpenNoteCommand.Execute(filePath);
        }
    }
    
    private void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        _viewModel.UpdatePreviewCommand.Execute(null);
    }
}
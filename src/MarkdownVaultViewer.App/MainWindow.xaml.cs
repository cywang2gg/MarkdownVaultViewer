using System.Windows;

namespace MarkdownVaultViewer.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        InitializeMenu();
    }
    
    private void InitializeMenu()
    {
        var menu = new Menu();
        var fileMenu = new MenuItem { Header = "File" };
        fileMenu.Items.Add(new MenuItem { Header = "Open Vault", Command = new RelayCommand(OpenVault)});
        menu.Items.Add(fileMenu);
    }
    
    private void OpenVault()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog();
        if (dialog.ShowDialog() == true)
        {
            // TODO: Load vault
        }
    }
}
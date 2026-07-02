using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.IO;
using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.App.Controls;

/// <summary>
/// 檔案樹控制項
/// </summary>
public class FileTreeControl : UserControl
{
    private readonly TreeView _treeView;
    
    public FileTreeControl()
    {
        _treeView = new TreeView
        {
            Background = System.Windows.Media.Brushes.White
        };
        
        Content = _treeView;
    }
    
    public void LoadVault(string vaultPath, VaultType vaultType)
    {
        _treeView.Items.Clear();
        
        var rootItem = new TreeViewItem
        {
            Header = Path.GetFileName(vaultPath),
            IsExpanded = true
        };
        
        LoadDirectory(vaultPath, rootItem, vaultType);
        _treeView.Items.Add(rootItem);
    }
    
    private void LoadDirectory(string path, TreeViewItem parentItem, VaultType vaultType)
    {
        var directories = Directory.GetDirectories(path)
            .Where(d => !ShouldSkipDirectory(d, vaultType));
        
        foreach (var dir in directories)
        {
            var dirItem = new TreeViewItem
            {
                Header = Path.GetFileName(dir),
                Tag = dir
            };
            
            LoadDirectory(dir, dirItem, vaultType);
            parentItem.Items.Add(dirItem);
        }
        
        var files = Directory.GetFiles(path, "*.md");
        foreach (var file in files)
        {
            var fileItem = new TreeViewItem
            {
                Header = Path.GetFileNameWithoutExtension(file),
                Tag = file
            };
            
            parentItem.Items.Add(fileItem);
        }
    }
    
    private bool ShouldSkipDirectory(string path, VaultType vaultType)
    {
        var name = Path.GetFileName(path);
        
        if (vaultType == VaultType.Logseq)
        {
            return name == "logseq" || name == ".git";
        }
        
        if (vaultType == VaultType.Obsidian)
        {
            return name == ".obsidian" || name == ".git";
        }
        
        return name.StartsWith(".");
    }
    
    public TreeViewItem? GetSelectedItem()
    {
        return _treeView.SelectedItem as TreeViewItem;
    }
}
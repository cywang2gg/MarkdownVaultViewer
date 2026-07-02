using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using System.Collections.ObjectModel;

namespace MarkdownVaultViewer.App.ViewModels;

public partial class BacklinksViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<BacklinkItem> _backlinks = new();
    
    [ObservableProperty]
    private int _backlinksCount = 0;
    
    [ObservableProperty]
    private string _currentPage = string.Empty;
    
    private readonly IVaultService _vaultService;
    
    public BacklinksViewModel(IVaultService vaultService)
    {
        _vaultService = vaultService;
    }
    
    public async Task LoadBacklinksAsync(string pageName)
    {
        CurrentPage = pageName;
        Backlinks.Clear();
        
        var vault = await _vaultService.GetVaultAsync();
        if (vault == null) return;
        
        // 找出所有引用此頁面的筆記
        foreach (var note in vault.Notes)
        {
            var links = note.Links.Where(l => l.TargetPage == pageName);
            if (links.Any())
            {
                Backlinks.Add(new BacklinkItem
                {
                    SourceNote = note,
                    LinkCount = links.Count(),
                    Preview = GetPreviewSnippet(note.RawMarkdown, pageName)
                });
            }
        }
        
        BacklinksCount = Backlinks.Count;
    }
    
    private string GetPreviewSnippet(string markdown, string pageName)
    {
        var lines = markdown.Split('\n');
        var snippetLines = new List<string>();
        
        foreach (var line in lines)
        {
            if (line.Contains($"[[{pageName}]]"))
            {
                snippetLines.Add(line.Trim());
                if (snippetLines.Count >= 3) break;
            }
        }
        
        return string.Join("\n", snippetLines);
    }
}

public class BacklinkItem
{
    public NoteFile SourceNote { get; set; }
    public int LinkCount { get; set; }
    public string Preview { get; set; } = string.Empty;
}
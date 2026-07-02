using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MarkdownVaultViewer.Core.Interfaces;
using System.Collections.ObjectModel;

namespace MarkdownVaultViewer.App.ViewModels;

public partial class TagsViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<TagItem> _tags = new();
    
    [ObservableProperty]
    private int _totalTags = 0;
    
    [ObservableProperty]
    private string _selectedTag = string.Empty;
    
    private readonly IVaultService _vaultService;
    
    public TagsViewModel(IVaultService vaultService)
    {
        _vaultService = vaultService;
    }
    
    public async Task LoadTagsAsync()
    {
        Tags.Clear();
        
        var vault = await _vaultService.GetVaultAsync();
        if (vault == null) return;
        
        var tagCounts = new Dictionary<string, int>();
        
        foreach (var note in vault.Notes)
        {
            foreach (var tag in note.Tags)
            {
                if (tagCounts.ContainsKey(tag.Name))
                {
                    tagCounts[tag.Name]++;
                }
                else
                {
                    tagCounts[tag.Name] = 1;
                }
            }
        }
        
        // Sort by count
        var sortedTags = tagCounts.OrderByDescending(t => t.Value);
        
        foreach (var tag in sortedTags)
        {
            Tags.Add(new TagItem
            {
                Name = tag.Key,
                Count = tag.Value
            });
        }
        
        TotalTags = Tags.Count;
    }
    
    [RelayCommand]
    private async Task SelectTag(string tagName)
    {
        SelectedTag = tagName;
        
        // TODO: Filter notes by tag
    }
}

public class TagItem
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
    
    public override string ToString()
    {
        return $"#{Name} ({Count})";
    }
}
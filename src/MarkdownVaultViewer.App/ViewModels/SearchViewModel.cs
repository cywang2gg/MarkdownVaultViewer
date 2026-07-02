using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Infrastructure.Search;
using System.Collections.ObjectModel;

namespace MarkdownVaultViewer.App.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    [ObservableProperty]
    private string _searchQuery = string.Empty;
    
    [ObservableProperty]
    private ObservableCollection<SearchResult> _searchResults = new();
    
    [ObservableProperty]
    private bool _isSearching = false;
    
    [ObservableProperty]
    private int _indexingProgress = 0;
    
    [ObservableProperty]
    private string _statusMessage = "Ready";
    
    private readonly SearchService _searchService;
    private readonly IVaultService _vaultService;
    
    public SearchViewModel(SearchService searchService, IVaultService vaultService)
    {
        _searchService = searchService;
        _vaultService = vaultService;
    }
    
    [RelayCommand]
    private async Task Search()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            SearchResults.Clear();
            return;
        }
        
        IsSearching = true;
        StatusMessage = "Searching...";
        
        try
        {
            var results = _searchService.Search(SearchQuery);
            
            SearchResults.Clear();
            foreach (var result in results)
            {
                SearchResults.Add(result);
            }
            
            StatusMessage = $"Found {SearchResults.Count} results";
        }
        finally
        {
            IsSearching = false;
        }
    }
    
    [RelayCommand]
    private async Task RebuildIndex()
    {
        var vault = await _vaultService.GetVaultAsync();
        if (vault == null)
        {
            StatusMessage = "No vault open";
            return;
        }
        
        StatusMessage = "Building search index...";
        
        var progress = new Progress<int>(percent =>
        {
            IndexingProgress = percent;
            StatusMessage = $"Indexing: {percent}%";
        });
        
        await _searchService.IndexVaultAsync(vault.Notes, progress);
        
        StatusMessage = "Index complete";
    }
    
    public async Task InitializeIndexAsync()
    {
        var vault = await _vaultService.GetVaultAsync();
        if (vault != null)
        {
            await _searchService.IndexVaultAsync(vault.Notes);
        }
    }
}
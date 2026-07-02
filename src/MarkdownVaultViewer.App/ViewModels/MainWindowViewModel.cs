using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using System.IO;

namespace MarkdownVaultViewer.App.ViewModels;

/// <summary>
/// 主視窗 ViewModel
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private Vault? _currentVault;
    
    [ObservableProperty]
    private NoteFile? _selectedNote;
    
    [ObservableProperty]
    private string _editorText = string.Empty;
    
    [ObservableProperty]
    private string _previewHtml = string.Empty;
    
    [ObservableProperty]
    private bool _isVaultOpen = false;
    
    [ObservableProperty]
    private string _statusMessage = "Ready";
    
    private readonly IVaultService _vaultService;
    private readonly IMarkdownRenderService _markdownService;
    
    public MainWindowViewModel(
        IVaultService vaultService,
        IMarkdownRenderService markdownService)
    {
        _vaultService = vaultService;
        _markdownService = markdownService;
    }
    
    [RelayCommand]
    private async Task OpenVault()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Select Vault Folder"
        };
        
        if (dialog.ShowDialog() == true)
        {
            StatusMessage = "Loading vault...";
            
            CurrentVault = await _vaultService.OpenVaultAsync(dialog.FolderName);
            IsVaultOpen = true;
            
            StatusMessage = $"Vault loaded: {CurrentVault.Name} ({CurrentVault.Notes.Count} notes)";
        }
    }
    
    [RelayCommand]
    private async Task OpenNote(string filePath)
    {
        if (CurrentVault == null) return;
        
        SelectedNote = await _vaultService.GetNoteByPathAsync(filePath);
        
        if (SelectedNote != null)
        {
            EditorText = SelectedNote.RawMarkdown;
            PreviewHtml = _markdownService.RenderWithWikiLinks(EditorText, CurrentVault);
            
            StatusMessage = $"Opened: {SelectedNote.Title}";
        }
    }
    
    [RelayCommand]
    private async Task SaveNote()
    {
        if (SelectedNote == null) return;
        
        SelectedNote.RawMarkdown = EditorText;
        await File.WriteAllTextAsync(SelectedNote.FilePath, EditorText);
        
        StatusMessage = $"Saved: {SelectedNote.Title}";
    }
    
    [RelayCommand]
    private void UpdatePreview()
    {
        if (CurrentVault != null)
        {
            PreviewHtml = _markdownService.RenderWithWikiLinks(EditorText, CurrentVault);
        }
    }
}
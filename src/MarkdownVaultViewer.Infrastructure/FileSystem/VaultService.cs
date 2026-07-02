using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using MarkdownVaultViewer.Core.Services;

namespace MarkdownVaultViewer.Infrastructure.FileSystem;

public class VaultService : IVaultService
{
    private Vault? _currentVault;
    private readonly IObsidianParser _obsidianParser;
    private readonly ILogseqParser _logseqParser;
    
    public VaultService(IObsidianParser obsidianParser, ILogseqParser logseqParser)
    {
        _obsidianParser = obsidianParser;
        _logseqParser = logseqParser;
    }
    
    public async Task<Vault> OpenVaultAsync(string path)
    {
        _currentVault = new Vault
        {
            RootPath = path,
            Name = Path.GetFileName(path),
            Type = Vault.DetectVaultType(path),
            LastOpened = DateTime.Now
        };
        
        await LoadNotesAsync(_currentVault);
        return _currentVault;
    }
    
    public Task CloseVaultAsync()
    {
        _currentVault = null;
        return Task.CompletedTask;
    }
    
    public Task<List<NoteFile>> GetAllNotesAsync()
    {
        return Task.FromResult(_currentVault?.Notes ?? new List<NoteFile>());
    }
    
    public Task<NoteFile?> GetNoteByPathAsync(string path)
    {
        var note = _currentVault?.Notes.FirstOrDefault(n => n.FilePath == path);
        return Task.FromResult(note);
    }
    
    public Task<Vault?> GetVaultAsync()
    {
        return Task.FromResult(_currentVault);
    }
    
    public Task<List<NoteFile>> GetNotesByTagAsync(string tagName)
    {
        var notes = _currentVault?.Notes
            .Where(n => n.Tags.Any(t => t.Name == tagName))
            .ToList() ?? new List<NoteFile>();
        return Task.FromResult(notes);
    }
    
    public Task<List<NoteFile>> GetBacklinksAsync(string pageName)
    {
        var backlinks = _currentVault?.Notes
            .Where(n => n.Links.Any(l => l.TargetPage == pageName))
            .ToList() ?? new List<NoteFile>();
        return Task.FromResult(backlinks);
    }
    
    private async Task LoadNotesAsync(Vault vault)
    {
        var mdFiles = Directory.GetFiles(vault.RootPath, "*.md", SearchOption.AllDirectories);
        
        foreach (var filePath in mdFiles)
        {
            var content = await File.ReadAllTextAsync(filePath);
            var note = new NoteFile
            {
                FilePath = filePath,
                RelativePath = filePath.Substring(vault.RootPath.Length + 1),
                Title = NoteFile.GetTitleFromPath(filePath),
                RawMarkdown = content,
                LastModified = File.GetLastWriteTime(filePath)
            };
            
            // Parse based on vault type
            if (vault.Type == VaultType.Obsidian)
            {
                note.FrontMatter = _obsidianParser.ParseFrontMatter(content);
                note.Links = _obsidianParser.ParseWikiLinks(content);
                note.Tags = _obsidianParser.ParseTags(content);
            }
            else if (vault.Type == VaultType.Logseq)
            {
                note.Blocks = _logseqParser.ParseBlocks(content);
                note.Tags = ExtractLogseqTags(note.Blocks);
            }
            
            vault.Notes.Add(note);
        }
    }
    
    private List<Tag> ExtractLogseqTags(List<Block> blocks)
    {
        var tags = new List<Tag>();
        
        foreach (var block in blocks)
        {
            if (block.Properties.TryGetValue("tags", out var tagsValue))
            {
                var tagNames = tagsValue.Split(' ', '#')
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.Trim());
                
                foreach (var tagName in tagNames)
                {
                    tags.Add(new Tag { Name = tagName });
                }
            }
        }
        
        return tags;
    }
}
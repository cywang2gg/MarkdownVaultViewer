namespace MarkdownVaultViewer.Infrastructure.FileSystem;

public class VaultService : IVaultService
{
    private Vault? _currentVault;
    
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
            
            vault.Notes.Add(note);
        }
    }
}
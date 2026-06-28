namespace MarkdownVaultViewer.Core.Interfaces;

/// <summary>
/// Vault 服務介面
/// </summary>
public interface IVaultService
{
    Task<Vault> OpenVaultAsync(string path);
    Task CloseVaultAsync();
    Task<List<NoteFile>> GetAllNotesAsync();
    Task<NoteFile?> GetNoteByPathAsync(string path);
}

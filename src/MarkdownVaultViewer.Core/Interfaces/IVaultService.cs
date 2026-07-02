using MarkdownVaultViewer.Core.Models;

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
    Task<Vault?> GetVaultAsync();
    Task<List<NoteFile>> GetNotesByTagAsync(string tagName);
    Task<List<NoteFile>> GetBacklinksAsync(string pageName);
}

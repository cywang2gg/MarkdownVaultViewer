namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// 知識庫類型
/// </summary>
public enum VaultType
{
    Normal,
    Obsidian,
    Logseq
}

/// <summary>
/// 知識庫模型
/// </summary>
public class Vault
{
    public string RootPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public VaultType Type { get; set; }
    public List<NoteFile> Notes { get; set; } = new();
    public DateTime LastOpened { get; set; }
    
    /// <summary>
    /// 判斷知識庫類型
    /// </summary>
    public static VaultType DetectVaultType(string rootPath)
    {
        // 檢查是否為 Obsidian vault
        if (Directory.Exists(Path.Combine(rootPath, ".obsidian")))
        {
            return VaultType.Obsidian;
        }
        
        // 檢查是否為 Logseq graph
        if (Directory.Exists(Path.Combine(rootPath, "logseq")) ||
            (Directory.Exists(Path.Combine(rootPath, "pages")) && 
             Directory.Exists(Path.Combine(rootPath, "journals"))))
        {
            return VaultType.Logseq;
        }
        
        return VaultType.Normal;
    }
}

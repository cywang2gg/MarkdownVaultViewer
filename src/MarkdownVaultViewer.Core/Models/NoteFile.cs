namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// 筆記檔案模型
/// </summary>
public class NoteFile
{
    public string FilePath { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string RawMarkdown { get; set; } = string.Empty;
    public FrontMatter? FrontMatter { get; set; }
    public List<WikiLink> Links { get; set; } = new();
    public List<Tag> Tags { get; set; } = new();
    public List<Block> Blocks { get; set; } = new();
    public DateTime LastModified { get; set; }
    
    /// <summary>
    /// 從檔案路徑取得標題
    /// </summary>
    public static string GetTitleFromPath(string filePath)
    {
        var fileName = Path.GetFileNameWithoutExtension(filePath);
        return fileName;
    }
}

namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// 標籤模型
/// </summary>
public class Tag
{
    public string Name { get; set; } = string.Empty;
    public string? ParentTag { get; set; }
    public List<NoteFile> Notes { get; set; } = new();
    
    /// <summary>
    /// 是否為巢狀標籤
    /// </summary>
    public bool IsNested => Name.Contains('/');
    
    /// <summary>
    /// 取得標籤層級
    /// </summary>
    public string[] GetTagLevels()
    {
        return Name.Split('/');
    }
    
    public override string ToString()
    {
        return $"#{Name}";
    }
}

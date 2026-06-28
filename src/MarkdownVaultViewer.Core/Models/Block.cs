namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// Logseq Block 模型
/// </summary>
public class Block
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int IndentLevel { get; set; }
    public int LineNumber { get; set; }
    public List<Block> Children { get; set; } = new();
    public Dictionary<string, string> Properties { get; set; } = new();
    public BlockTaskStatus? TaskStatus { get; set; }
    
    /// <summary>
    /// 是否有子 block
    /// </summary>
    public bool HasChildren => Children.Count > 0;
    
    /// <summary>
    /// 是否有 properties
    /// </summary>
    public bool HasProperties => Properties.Count > 0;
}

/// <summary>
/// Block 任務狀態
/// </summary>
public enum BlockTaskStatus
{
    TODO,
    DOING,
    DONE,
    LATER,
    NOW,
    CANCELLED
}

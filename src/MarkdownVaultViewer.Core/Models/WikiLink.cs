namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// WikiLink 模型（雙向連結）
/// </summary>
public class WikiLink
{
    /// <summary>
    /// 原始文字，例如 [[Page|Alias]]
    /// </summary>
    public string RawText { get; set; } = string.Empty;
    
    /// <summary>
    /// 目標頁面名稱
    /// </summary>
    public string TargetPage { get; set; } = string.Empty;
    
    /// <summary>
    /// 顯示別名（可選）
    /// </summary>
    public string? Alias { get; set; }
    
    /// <summary>
    /// 是否為嵌入（![[image.png]]）
    /// </summary>
    public bool IsEmbed { get; set; }
    
    /// <summary>
    /// 目標檔案路徑（解析後）
    /// </summary>
    public string? TargetFilePath { get; set; }
    
    /// <summary>
    /// 是否找到目標檔案
    /// </summary>
    public bool IsResolved { get; set; }
    
    /// <summary>
    /// 解析 WikiLink
    /// </summary>
    public static WikiLink Parse(string rawText, bool isEmbed = false)
    {
        var link = new WikiLink
        {
            RawText = rawText,
            IsEmbed = isEmbed
        };
        
        // 移除 [[ 和 ]]
        var content = rawText.Trim('[', ']', '!');
        
        // 檢查是否有別名
        var pipeIndex = content.IndexOf('|');
        if (pipeIndex >= 0)
        {
            link.TargetPage = content.Substring(0, pipeIndex).Trim();
            link.Alias = content.Substring(pipeIndex + 1).Trim();
        }
        else
        {
            link.TargetPage = content.Trim();
        }
        
        return link;
    }
}

using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.Core.Interfaces;

/// <summary>
/// Logseq 解析服務介面
/// </summary>
public interface ILogseqParser
{
    List<Block> ParseBlocks(string markdown);
    Dictionary<string, string> ParseProperties(string blockContent);
    BlockTaskStatus? ParseTaskStatus(string blockContent);
}

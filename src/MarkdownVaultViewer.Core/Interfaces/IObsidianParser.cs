using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.Core.Interfaces;

/// <summary>
/// Obsidian 解析服務介面
/// </summary>
public interface IObsidianParser
{
    FrontMatter? ParseFrontMatter(string markdown);
    List<WikiLink> ParseWikiLinks(string markdown);
    List<Tag> ParseTags(string markdown);
}

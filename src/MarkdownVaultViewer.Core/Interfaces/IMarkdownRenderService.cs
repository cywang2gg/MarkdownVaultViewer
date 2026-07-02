using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.Core.Interfaces;

/// <summary>
/// Markdown 渲染服務介面
/// </summary>
public interface IMarkdownRenderService
{
    string RenderToHtml(string markdown);
    string RenderWithWikiLinks(string markdown, Vault vault);
}

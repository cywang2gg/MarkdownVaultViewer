using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using System.Text.RegularExpressions;

namespace MarkdownVaultViewer.Core.Services;

/// <summary>
/// Markdown 渲染服務實作
/// </summary>
public class MarkdownRenderService : IMarkdownRenderService
{
    private readonly Markdig.MarkdownPipeline _pipeline;
    
    public MarkdownRenderService()
    {
        _pipeline = new Markdig.MarkdownPipelineBuilder()
            .Build();
    }
    
    public string RenderToHtml(string markdown)
    {
        return Markdig.Markdown.ToHtml(markdown, _pipeline);
    }
    
    public string RenderWithWikiLinks(string markdown, Vault vault)
    {
        var html = RenderToHtml(markdown);
        
        // 轉換 WikiLink
        html = ConvertWikiLinks(html, vault);
        
        return html;
    }
    
    private string ConvertWikiLinks(string html, Vault vault)
    {
        var wikiLinkPattern = @"\[\[([^\]]+)\]\]";
        return Regex.Replace(html, wikiLinkPattern, match =>
        {
            var content = match.Groups[1].Value;
            var parts = content.Split('|');
            var pageName = parts[0].Trim();
            var alias = parts.Length > 1 ? parts[1].Trim() : pageName;
            
            return $"<a href=\"internal://{pageName}\" class=\"wiki-link\">{alias}</a>";
        });
    }
}

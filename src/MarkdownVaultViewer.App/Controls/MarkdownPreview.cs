using System.Windows.Controls;
using Microsoft.Web.WebView2.Wpf;

namespace MarkdownVaultViewer.App.Controls;

/// <summary>
/// WebView2 預覽控制項（WPF 版本）
/// </summary>
public class MarkdownPreview : UserControl
{
    private readonly WebView2 _webView;
    
    public MarkdownPreview()
    {
        _webView = new WebView2();
        Content = _webView;
    }
    
    public void RenderHtml(string html)
    {
        var fullHtml = GenerateFullHtml(html);
        _webView.NavigateToString(fullHtml);
    }
    
    public void NavigateToUrl(string url)
    {
        _webView.CoreWebView2.Navigate(url);
    }
    
    public async Task EnsureInitializedAsync()
    {
        await _webView.EnsureCoreWebView2Async(null);
    }
    
    private string GenerateFullHtml(string content)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
            line-height: 1.6;
            padding: 20px;
            max-width: 800px;
        }}
        h1, h2, h3 {{ color: #333; }}
        code {{ background: #f5f5f5; padding: 2px 6px; border-radius: 3px; }}
        pre {{ background: #2d2d2d; color: #f8f8f2; padding: 15px; border-radius: 5px; }}
        .wiki-link {{ color: #667eea; text-decoration: none; }}
        .wiki-link:hover {{ text-decoration: underline; }}
    </style>
</head>
<body>
{content}
</body>
</html>";
    }
}
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Documents;
using System.IO;
using System.Text;
using System.Text.Json;

namespace MarkdownVaultViewer.Infrastructure.Export;

public class ExportService
{
    private readonly IMarkdownRenderService _markdownService;
    
    public ExportService(IMarkdownRenderService markdownService)
    {
        _markdownService = markdownService;
    }
    
    public async Task ExportToHtmlAsync(List<NoteFile> notes, string outputPath, bool includeBacklinks)
    {
        var htmlContent = GenerateHtmlIndex(notes, includeBacklinks);
        
        Directory.CreateDirectory(outputPath);
        
        // Write index.html
        await File.WriteAllTextAsync(Path.Combine(outputPath, "index.html"), htmlContent);
        
        // Write individual pages
        foreach (var note in notes)
        {
            var noteHtml = GenerateNoteHtml(note, includeBacklinks);
            var notePath = Path.Combine(outputPath, $"{note.Title}.html");
            await File.WriteAllTextAsync(notePath, noteHtml);
        }
    }
    
    private string GenerateHtmlIndex(List<NoteFile> notes, bool includeBacklinks)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang='zh-TW'>");
        sb.AppendLine("<head>");
        sb.AppendLine("<meta charset='UTF-8'>");
        sb.AppendLine("<title>Vault Export</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body { font-family: -apple-system, sans-serif; max-width: 800px; margin: 0 auto; padding: 20px; }");
        sb.AppendLine("h1 { color: #333; }");
        sb.AppendLine("ul { list-style-type: none; padding: 0; }");
        sb.AppendLine("li { margin: 10px 0; }");
        sb.AppendLine("a { color: #667eea; text-decoration: none; }");
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("<h1>Vault Contents</h1>");
        sb.AppendLine("<ul>");
        
        foreach (var note in notes)
        {
            sb.AppendLine($"<li><a href='{note.Title}.html'>{note.Title}</a></li>");
        }
        
        sb.AppendLine("</ul>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        
        return sb.ToString();
    }
    
    private string GenerateNoteHtml(NoteFile note, bool includeBacklinks)
    {
        var content = _markdownService.RenderToHtml(note.RawMarkdown);
        
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang='zh-TW'>");
        sb.AppendLine("<head>");
        sb.AppendLine("<meta charset='UTF-8'>");
        sb.AppendLine($"<title>{note.Title}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body { font-family: -apple-system, sans-serif; max-width: 800px; margin: 0 auto; padding: 20px; }");
        sb.AppendLine("h1, h2, h3 { color: #333; }");
        sb.AppendLine("code { background: #f5f5f5; padding: 2px 6px; border-radius: 3px; }");
        sb.AppendLine("pre { background: #2d2d2d; color: #f8f8f2; padding: 15px; border-radius: 5px; }");
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine($"<h1>{note.Title}</h1>");
        sb.AppendLine(content);
        
        if (includeBacklinks && note.Links.Any())
        {
            sb.AppendLine("<hr/>");
            sb.AppendLine("<h2>Backlinks</h2>");
            sb.AppendLine("<ul>");
            foreach (var link in note.Links)
            {
                sb.AppendLine($"<li><a href='{link.TargetPage}.html'>{link.TargetPage}</a></li>");
            }
            sb.AppendLine("</ul>");
        }
        
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        
        return sb.ToString();
    }
    
    public async Task ExportToJsonAsync(List<NoteFile> notes, string outputPath)
    {
        var json = JsonSerializer.Serialize(notes, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        
        await File.WriteAllTextAsync(outputPath, json);
    }
}
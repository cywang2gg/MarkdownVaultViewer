using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using System.Text.RegularExpressions;
using YamlDotNet.Serialization;

namespace MarkdownVaultViewer.Core.Services;

public class ObsidianParser : IObsidianParser
{
    private readonly IDeserializer _yamlDeserializer;
    
    public ObsidianParser()
    {
        _yamlDeserializer = new DeserializerBuilder().Build();
    }
    
    public FrontMatter? ParseFrontMatter(string markdown)
    {
        var frontMatterPattern = @"^---\s*\n(.*?)\n---\s*\n";
        var match = Regex.Match(markdown, frontMatterPattern, RegexOptions.Multiline);
        
        if (!match.Success) return null;
        
        try
        {
            var yamlContent = match.Groups[1].Value;
            var properties = _yamlDeserializer.Deserialize<Dictionary<string, object>>(yamlContent);
            
            return new FrontMatter { Properties = properties };
        }
        catch
        {
            return null;
        }
    }
    
    public List<WikiLink> ParseWikiLinks(string markdown)
    {
        var links = new List<WikiLink>();
        var pattern = @"(!?)\[\[([^\]]+)\]\]";
        
        foreach (Match match in Regex.Matches(markdown, pattern))
        {
            var isEmbed = match.Groups[1].Value == "!";
            var content = match.Groups[2].Value;
            links.Add(WikiLink.Parse(content, isEmbed));
        }
        
        return links;
    }
    
    public List<Tag> ParseTags(string markdown)
    {
        var tags = new List<Tag>();
        var pattern = @"#(\w+(?:/\w+)*)";
        
        foreach (Match match in Regex.Matches(markdown, pattern))
        {
            tags.Add(new Tag { Name = match.Groups[1].Value });
        }
        
        return tags;
    }
}
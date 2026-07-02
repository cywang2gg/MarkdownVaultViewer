using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Models;
using System.Text.RegularExpressions;

namespace MarkdownVaultViewer.Core.Services;

/// <summary>
/// Logseq 解析服務實作
/// </summary>
public class LogseqParser : ILogseqParser
{
    public List<Block> ParseBlocks(string markdown)
    {
        var blocks = new List<Block>();
        var lines = markdown.Split('\n');
        var blockStack = new Stack<Block>();
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var indentLevel = GetIndentLevel(line);
            var content = line.TrimStart('-', ' ', '\t');
            
            var block = new Block
            {
                Content = content,
                IndentLevel = indentLevel,
                LineNumber = i + 1,
                TaskStatus = ParseTaskStatus(content),
                Properties = ParseProperties(content)
            };
            
            // 根據縮排層級建立樹狀結構
            while (blockStack.Count > indentLevel)
            {
                blockStack.Pop();
            }
            
            if (blockStack.Count == 0)
            {
                blocks.Add(block);
            }
            else
            {
                blockStack.Peek().Children.Add(block);
            }
            
            blockStack.Push(block);
        }
        
        return blocks;
    }
    
    public Dictionary<string, string> ParseProperties(string blockContent)
    {
        var properties = new Dictionary<string, string>();
        var pattern = @"(\w+)::\s*(.+)";
        
        foreach (Match match in Regex.Matches(blockContent, pattern))
        {
            var key = match.Groups[1].Value;
            var value = match.Groups[2].Value.Trim();
            properties[key] = value;
        }
        
        return properties;
    }
    
    public BlockTaskStatus? ParseTaskStatus(string blockContent)
    {
        if (blockContent.Contains("TODO")) return BlockTaskStatus.TODO;
        if (blockContent.Contains("DOING")) return BlockTaskStatus.DOING;
        if (blockContent.Contains("DONE")) return BlockTaskStatus.DONE;
        if (blockContent.Contains("LATER")) return BlockTaskStatus.LATER;
        if (blockContent.Contains("NOW")) return BlockTaskStatus.NOW;
        
        return null;
    }
    
    private int GetIndentLevel(string line)
    {
        var indent = 0;
        foreach (char c in line)
        {
            if (c == ' ' || c == '\t') indent++;
            else break;
        }
        return indent / 2; // 每兩個空格一個層級
    }
}

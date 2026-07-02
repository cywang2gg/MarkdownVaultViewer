using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkdownVaultViewer.Core.Models;
using MarkdownVaultViewer.Core.Services;

namespace MarkdownVaultViewer.Tests;

[TestClass]
public class LogseqParserTests
{
    [TestMethod]
    public void ParseBlocks_SimpleBlock_ReturnsCorrectStructure()
    {
        var parser = new LogseqParser();
        var markdown = "- Parent\n  - Child\n    - Grandchild";
        
        var blocks = parser.ParseBlocks(markdown);
        
        Assert.AreEqual(1, blocks.Count);
        Assert.AreEqual("Parent", blocks[0].Content);
        Assert.AreEqual(1, blocks[0].Children.Count);
    }
    
    [TestMethod]
    public void ParseTaskStatus_TODO_ReturnsCorrectStatus()
    {
        var parser = new LogseqParser();
        var status = parser.ParseTaskStatus("- TODO Task");
        
        Assert.AreEqual(BlockTaskStatus.TODO, status);
    }
}
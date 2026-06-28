using System.Windows.Controls;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;

namespace MarkdownVaultViewer.App.Controls;

/// <summary>
/// Markdown 編輯器控制項
/// </summary>
public class MarkdownEditor : UserControl
{
    private readonly TextEditor _textEditor;
    
    public MarkdownEditor()
    {
        _textEditor = new TextEditor
        {
            FontFamily = new System.Windows.Media.FontFamily("Consolas"),
            FontSize = 14,
            ShowLineNumbers = true,
            WordWrap = true,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        
        // 設定 Markdown syntax highlighting
        _textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Markdown");
        
        Content = _textEditor;
    }
    
    public string Text => _textEditor.Text;
    
    public void SetText(string text)
    {
        _textEditor.Text = text;
    }
    
    public void Clear()
    {
        _textEditor.Clear();
    }
}
namespace MarkdownVaultViewer.Core.Models;

/// <summary>
/// YAML Frontmatter 模型
/// </summary>
public class FrontMatter
{
    public Dictionary<string, object> Properties { get; set; } = new();
    
    /// <summary>
    /// 取得屬性值
    /// </summary>
    public T? GetProperty<T>(string key)
    {
        if (Properties.TryGetValue(key, out var value))
        {
            if (value is T typedValue)
            {
                return typedValue;
            }
        }
        return default;
    }
    
    /// <summary>
    /// 設定屬性值
    /// </summary>
    public void SetProperty(string key, object value)
    {
        Properties[key] = value;
    }
    
    /// <summary>
    /// 是否有此屬性
    /// </summary>
    public bool HasProperty(string key)
    {
        return Properties.ContainsKey(key);
    }
}

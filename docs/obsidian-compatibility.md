# Obsidian 相容性

## Obsidian 架構特點

- **Document-based**: 以文件為核心單位
- **Vault 結構**:
  - `.obsidian/` - 設定檔
  - `attachments/` - 附件（常用名稱）
  - 任意資料夾結構
- **檔案格式**: Markdown + YAML Frontmatter

## 支援的 Obsidian 語法

### YAML Frontmatter

```yaml
---
title: 文章標題
tags:
  - AI
  - investment
created: 2026-06-28
modified: 2026-06-28
author: Your Name
---
```

### WikiLink

```markdown
[[頁面名稱]]
[[頁面名稱|顯示文字]]
![[圖片.png]]  // 嵌入圖片
![[筆記.md]]   // 嵌入其他筆記
```

### Tag

```markdown
#標籤
#巢狀/標籤
```

### Internal Link

```markdown
[[頁面#標題]]
[[頁面#^block-id]]
```

### Properties (v1.4+)

```yaml
---
title: My Note
type: literature
status: in-progress
publish: true
---
```

## 解析策略

1. **保留 frontmatter 格式**: 不自動重排 YAML
2. **支援多種屬性類型**: string, number, date, list, boolean
3. **識別內部連結**: WikiLink 和 embed
4. **支援 tag 提取**: 行內 tag 和 frontmatter tags

## 重要原則

⚠️ **保留 YAML frontmatter 格式**

- 不自動重排屬性順序
- 保留註解
- 保留自訂屬性
- 不自動新增預設屬性

## Obsidian 檔測

如果資料夾包含 `.obsidian/` 目錄，則識別為 Obsidian vault。

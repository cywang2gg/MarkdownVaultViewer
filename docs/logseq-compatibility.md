# Logseq 相容性

## Logseq 架構特點

- **Block-based**: 以 block（列表項）為核心單位
- **檔案結構**:
  - `pages/` - 一般頁面
  - `journals/` - 日記
  - `logseq/` - 設定檔
- **檔案格式**: Markdown 或 Org-mode

## 支援的 Logseq 語法

### Block 層級結構

```markdown
- 父 block
  - 子 block
    - 孫 block
```

### TODO 狀態

```markdown
- TODO 待辦事項
- DOING 進行中
- DONE 已完成
- LATER 稍後
- NOW 現在
```

### Block Properties

```markdown
- 任務標題
  deadline:: 2026-06-30
  tags:: #work #important
  id:: 664f1234-xxxx
```

### WikiLink

```markdown
[[頁面名稱]]
[[頁面名稱|別名]]
((block-id))  // block reference
```

### Tag

```markdown
#標籤名稱
tags:: #tag1 #tag2
```

### Journal 檔名格式

```
journals/2026_06_28.md
journals/2026_06_29.md
```

## 解析策略

1. **保留原始結構**: 不自動格式化 block 縮排
2. **解析 block properties**: 提取 `key:: value` 格式
3. **支援 TODO 切換**: TODO/DOING/DONE 狀態
4. **識別 block ID**: 支援 `((block-id))` reference

## 重要原則

⚠️ **不破壞原始檔案格式**

- 只解析，不自動格式化整篇
- 保留縮排結構
- 保留 block properties 格式
- 保留 block ID

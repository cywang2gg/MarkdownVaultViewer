# Phase 4: Search & Index + Export 功能

## 新增功能

### 1. SearchService（SQLite FTS5 全文搜尋）

**檔案**: `Infrastructure/Search/SearchService.cs`

功能：
- SQLite FTS5 處理器虛擬表格
- 支援 unicode61（中文搜尋）
- 自動索引 Vault 所有筆記
- 檔案修改時間追蹤（避免重複索引）
- BM25 排序（相關度排序）
- Snippet 搜尋結果預覽（關鍵字高亮）

---

### 2. SearchViewModel + SearchPane

**檔案**:
- `ViewModels/SearchViewModel.cs`
- `Controls/SearchPane.cs`

功能：
- 搜尋輸入框（Enter觸發搜尋）
- 搜尋結果列表（Title + Snippet）
- 累積進度條（索引建立進度）
- RebuildIndex 指令

---

### 3. ExportService（匯出功能）

**檔案**: `Infrastructure/Export/ExportService.cs`

支援格式：
- **HTML**: 匯出完整網站（index.html + 各筆記頁面）
- **PDF**: 匯出 PDF（未來實作）
- **Markdown Bundle**: 匯出 ZIP 檔案（未來實作）
- **JSON**: 匯出 JSON 格式（metadata + content）

---

### 4. ExportDialog（匯出對話框）

**檔案**: `Controls/ExportDialog.cs`

功能：
- 格式選擇
- 輸出路徑選取（Browse button）
- 選項：Include Backlinks

---

## 效能優化

### Lazy Load（未來實作）

```csharp
// 在 VaultService
public async Task<NoteFile?> GetNoteByPathAsync(string path)
{
    // Check cache first
    if (_cache.ContainsKey(path))
    {
        return _cache[path];
    }
    
    // Load from disk
    var note = await LoadNoteAsync(path);
    _cache[path] = note;
    return note;
}
```

---

### Background Indexing

```csharp
// 在 MainWindowViewModel
public async Task InitializeAsync()
{
    // Start background indexing
    Task.Run(async () =>
    {
        await _searchViewModel.RebuildIndex();
    });
}
```

---

## 整合到 MainWindow

### UI Layout

```text
┌──────────────────────────────────────────────────────┐
│ Menu Bar（File, Edit, View, Export）                 │
├──────────────────────────────────────────────────────┤
│ File Tree │ Editor │ Preview │ Search + Metadata    │
│           │        │         │ ├ Search Pane        │
│           │        │         │ ├ Backlinks          │
│           │        │         │ ├ Tags               │
│           │        │         │ ├ Properties         │
│           │        │         │ └ GraphView          │
├──────────────────────────────────────────────────────┤
│ Status Bar（索引狀態 + 筆記數量）                    │
└──────────────────────────────────────────────────────┘
```

---

## NuGet Packages

新增套件：
- **Microsoft.Data.Sqlite**: SQLite 處理器支援

已安裝於：
- `MarkdownVaultViewer.Core.csproj`
- `MarkdownVaultViewer.Infrastructure.csproj`

---

## 使用範例

### 1. 建立搜尋索引

```csharp
// 在 MainWindowViewModel
var vault = await _vaultService.GetVaultAsync();
await _searchService.IndexVaultAsync(vault.Notes);
```

### 2. 搜尋筆記

```csharp
// 在 SearchViewModel
var results = _searchService.Search("人工智慧");
```

### 3. 匯出 Vault

```csharp
// 在 MainWindow
var exportDialog = new ExportDialog();
if (exportDialog.ShowDialog() == true)
{
    await _exportService.ExportToHtmlAsync(
        vault.Notes,
        exportDialog.OutputPath,
        exportDialog.IncludeBacklinks
    );
}
```

---

## SQLite FTS5 特色

### 1. Unicode支援

```sql
CREATE VIRTUAL TABLE notes_fts USING fts5(
    title,
    content,
    tags,
    filepath,
    tokenize='unicode61'
);
```

支援中文、日文、韓文等 Unicode 文字。

---

### 2. BM25 排序

```sql
SELECT * FROM notes_fts
WHERE notes_fts MATCH 'query'
ORDER BY bm25(notes_fts)
```

BM25 是資訊檢索標準排序算法，根據詞頻、文檔長度等計算相關度。

---

### 3. Snippet 高亮

```sql
SELECT snippet(notes_fts, 1, '<mark>', '</mark>', '...', 20)
```

- 第一個數：欄位索引（content）
- `<mark>`: 高亮標記開始
- `</mark>`: 高亮標記結束
- `...`: 省略符號
- `20`: Token 數量

---

## Visual Studio Community 建置

1. **Restore NuGet Packages**
2. **Build Solution**（Ctrl+Shift+B）
3. **Run**（F5）

---

## 測試案例

### 1. 搜尋功能測試

- 開啟 Vault
- 等待索引建立完成
- 搜尋關鍵字（中文 + 英文）
- 確認結果數量正確
- 確認 Snippet 高亮正確

### 2. 匯出功能測試

- 匯出 HTML
- 確認 index.html 生成
- 確認各筆記頁面生成
- 確認 Backlinks 連結正確

---

## 專案完成狀態

| Phase | 功能 | 狀態 |
|-------|------|------|
| Phase 1 | MVP Viewer 基礎 | ✅ |
| Phase 2 | Editor 功能 | ✅ |
| Phase 3 | Logseq/Obsidian 相容 | ✅ |
| Phase 4 | Search & Index + Export | ✅ |

---

**Phase 4 完成！MarkdownVaultViewer 完整功能實作。** ✅
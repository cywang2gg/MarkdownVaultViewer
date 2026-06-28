# Phase 3: Logseq/Obsidian進階相容功能

## 新增功能

### 1. BacklinksPane（反向連結面板）

**檔案**: `Controls/BacklinksPane.cs`
**ViewModel**: `ViewModels/BacklinksViewModel.cs`

功能：
- 顯示引用目前筆記的其他筆記
- 顯示引用次數
- 顯示引用片段預覽
- 點擊可開啟引用筆記

---

### 2. GraphViewControl（知識圖譜視覺化）

**檔案**: `Controls/GraphViewControl.cs`

功能：
- 使用 Canvas 繪製節點和連結
- Node = Note, Edge = WikiLink
- 節點顯示筆記標題
- 連結顯示引用關係

未來可改用：
- WebView2 + D3.js
- Cytoscape.js
- 更豐富的視覺效果

---

### 3. JournalControl（日記控制項）

**檔案**: `Controls/JournalControl.cs`

功能：
- Calendar選取日期
- 自動載入 Logseq journal 檔案
- 檔名格式：`2026_06_28.md`
- 快捷建立今日 journal

---

### 4. FrontmatterEditor（YAML Frontmatter 編輯器）

**檔案**: `Controls/FrontmatterEditor.cs`

功能：
- UI 編輯 Obsidian properties
- 顯示 key-value pairs
- 支援新增屬性
- 保留 YAML 格式

---

### 5. TagsViewModel（標籤管理）

**檔案**: `ViewModels/TagsViewModel.cs`

功能：
- 統計 vault 所有 tags
- 按引用次數排序
- 點擊 tag 篩選筆記
- 顯示 tag 數量

---

### 6. VaultService 擴充功能

新增方法：
- `GetVaultAsync()`: 取得目前 vault
- `GetNotesByTagAsync()`: 按標籤篩選筆記
- `GetBacklinksAsync()`: 取得反向連結
- `ExtractLogseqTags()`: 從 blocks 提取 tags

---

## 整合到 MainWindow

### UI Layout（建議）

```text
┌──────────────────────────────────────────────────────┐
│ Menu Bar                                             │
├──────────────────────────────────────────────────────┤
│ File Tree │ Editor │ Preview │ Metadata Pane        │
│           │        │         │ ├ Backlinks          │
│           │        │         │ ├ Tags               │
│           │        │         │ ├ Properties         │
│           │        │         │ └ GraphView          │
├──────────────────────────────────────────────────────┤
│ Status Bar                                           │
└──────────────────────────────────────────────────────┘
```

---

## 使用範例

### 1. 開啟筆記並顯示 Backlinks

```csharp
// 在 MainWindowViewModel
await _backlinksViewModel.LoadBacklinksAsync(selectedNote.Title);
_backlinksPane.UpdateBacklinks(selectedNote.Title);
```

### 2. 顯示知識圖譜

```csharp
// 在 MainWindow
var notes = await _vaultService.GetAllNotesAsync();
_graphViewControl.RenderGraph(notes);
```

### 3. 選取 Journal 日期

```csharp
// 在 JournalControl
var selectedDate = _journalControl.GetSelectedDate();
var journalFileName = _journalControl.GetJournalFileName(selectedDate.Value);
```

### 4. 編輯 Frontmatter

```csharp
// 在 MainWindow
_frontmatterEditor.LoadFrontmatter(note.FrontMatter);
var updatedFrontmatter = _frontmatterEditor.GetFrontmatter();
```

---

## 下一步（Phase 4）

1. **SQLite FTS5 全文搜尋**
   - 建立索引
   - 支援中文搜尋
   - 快速查詢

2. **效能優化**
   - Lazy load notes
   - Cache parsed content
   - Background indexing

3. **匯出功能**
   - 匯出 HTML
   - 匯出 PDF
   - 匯出整個 vault

---

## Visual Studio Community 建置

1. **Build Solution**（Ctrl+Shift+B）
2. **Run**（F5）
3. **Debug**：
   - Backlinks 功能測試
   - GraphView 測試
   - Journal 測試

---

## 測試建議

### 測試案例

1. **Backlinks**：
   - 開啟有被引用的筆記
   - 確認 backlinks 數量正確
   - 確認引用片段正確

2. **GraphView**：
   - 開啟 vault
   - 確認節點數量 =筆記數量
   - 確認連結數量 = WikiLink數量

3. **Journal**：
   - 選取不同日期
   - 確認檔名格式正確

4. **Frontmatter**：
   - 開啟有 frontmatter 的筆記
   - 確認屬性顯示正確
   - 確認修改後保存正確

---

**Phase 3 完成，Logseq/Obsidian 進階相容功能實作完成。** ✅
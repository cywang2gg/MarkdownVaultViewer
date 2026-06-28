# 架構設計

## 分層架構

```
┌─────────────────────────────────────────────────────────────┐
│                        UI Layer                              │
│  MainWindow, FileTree, EditorPane, PreviewPane             │
│  MetadataPane, BacklinkPane, SearchPanel                   │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                        │
│  VaultService, FileService, MarkdownService                │
│  LinkResolver, SearchService, LogseqParser, ObsidianParser │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                           │
│  Vault, NoteFile, Block, WikiLink, FrontMatter, Tag        │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                   Infrastructure Layer                      │
│  SQLite Index, File Watcher, Settings, Export              │
└─────────────────────────────────────────────────────────────┘
```

## 核心模組說明

### UI Layer

- **MainWindow**: 主視窗，包含所有 UI 元素
- **FileTree**: 檔案樹狀結構
- **EditorPane**: Markdown 編輯器
- **PreviewPane**: WebView2 預覽
- **MetadataPane**: 顯示 frontmatter / properties
- **BacklinkPane**: 顯示反向連結
- **SearchPanel**: 搜尋面板

### Application Layer

- **VaultService**: 管理知識庫（開啟、關閉、索引）
- **FileService**: 檔案操作（讀取、寫入、監控）
- **MarkdownService**: Markdown 渲染
- **LinkResolver**: 解析 WikiLink
- **SearchService**: 全文搜尋
- **LogseqParser**: 解析 Logseq block 結構
- **ObsidianParser**: 解析 Obsidian frontmatter

### Domain Layer

- **Vault**: 知識庫模型
- **NoteFile**: 筆記檔案模型
- **Block**: Logseq block 模型
- **WikiLink**: 雙向連結模型
- **FrontMatter**: YAML frontmatter 模型
- **Tag**: 標籤模型

### Infrastructure Layer

- **SQLiteIndexRepository**: SQLite 搜尋索引
- **FileSystemWatcherAdapter**: 檔案系統監控
- **SettingsRepository**: 設定檔管理
- **ExportService**: 匯出功能

## 資料流

```
使用者操作 → UI Layer → Application Layer → Domain Layer → Infrastructure Layer
                                ↓
                          Markdown 檔案
```

## 設計原則

1. **單一職責原則**: 每個服務只負責一件事
2. **依賴注入**: 使用 DI 容器管理服務生命週期
3. **MVVM 模式**: UI 與邏輯分離
4. **可測試性**: 核心邏輯與 UI 解耦
5. **不破壞原始格式**: 尊重使用者的 Markdown 結構

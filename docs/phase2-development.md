# Phase 2: Editor 功能開發指南

## 新增功能

### 1. Markdown Editor 控制項

**檔案**: `Controls/MarkdownEditor.cs`

- 使用 AvalonEdit 作為編輯器核心
- 支援 Markdown syntax highlighting
- 設定 Consolas 字體、行號、Word wrap

### 2. WebView2 Preview 控制項

**檔案**: `Controls/MarkdownPreview.cs`

- 使用 WebView2 渲染 HTML
- 內建 GitHub-style CSS
- 支援 WikiLink 樣式

### 3. File Tree 控制項

**檔案**: `Controls/FileTreeControl.cs`

- TreeView 顯示檔案結構
- 根據 VaultType 過濾不需要的目錄
- 點擊檔案開啟筆記

### 4. MainWindow ViewModel

**檔案**: `ViewModels/MainWindowViewModel.cs`

使用 CommunityToolkit.Mvvm：

- ObservableProperty: 自動通知屬性變化
- RelayCommand: 自動生成命令

功能：
- OpenVault: 開啟知識庫
- OpenNote: 開啟筆記
- SaveNote: 儲存筆記
- UpdatePreview: 更新預覽

### 5. DI Container

**檔案**: `App.xaml.cs`

使用 Microsoft.Extensions.DependencyInjection：

- 註冊所有服務
- ViewModels
- Views

### 6. Settings Service

**檔案**: `Settings/SettingsService.cs`

- 配置檔位置: `%APPDATA%\MarkdownVaultViewer\config.json`
- 支援最近開啟的 vault
- 支援編輯器、預覽、視窗設定

---

## Visual Studio Community 使用指南

### 1. 開啟專案

1. 選擇 **Open a project or solution**
2. 選擇 `MarkdownVaultViewer.sln`

### 2. 建置專案

1. 參數: **Build → Build Solution**
2. 或按 **Ctrl+Shift+B**

### 3. 執行專案

1. 參數: **Debug → Start Debugging**
2. 或按 **F5**

### 4. NuGet 套件管理

1. 參數: **Tools → NuGet Package Manager → Manage NuGet Packages for Solution**
2. 安裝必要的套件

---

## 下一步（Phase 3）

- Search 功能（SQLite FTS5）
- Backlinks 顯示
- Graph View（簡版）
- Daily Journal 支援
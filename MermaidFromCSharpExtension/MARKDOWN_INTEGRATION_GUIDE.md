# Visual Studio Markdown Mermaid Auto 整合指南

## ?? 目標
在 Visual Studio 的 Markdown 編輯器中，當輸入 `` ```mermaid-auto `` 時觸發 C# 程式碼分析並生成 Mermaid 圖表。

## ?? 問題分析

Visual Studio **沒有內建的 Markdown 渲染攔截器 API**。因此我們需要使用其他方式整合：

### 方案 1: 使用 VS Command（? 已實作）

透過 **工具** 選單中的命令來觸發處理。

**使用方式：**
1. 在 .md 文件中輸入：
   ````markdown
   ```mermaid-auto
   ClassName
   ```
   ````

2. 執行命令：
   - **工具** > **處理 Mermaid Auto 區塊**
   - 或設定快捷鍵（Ctrl+K, Ctrl+M）

3. 文件內容會被自動替換為生成的 Mermaid 圖表

**優點：**
- ? 簡單直接
- ? 使用者可控制何時觸發
- ? 不需要額外的 Markdown 預覽整合

**缺點：**
- ? 需要手動執行命令
- ? 不是即時的

---

### 方案 2: 文字編輯器擴展（?? 部分實作）

監聽 Markdown 文件的文字變更事件。

**檔案：** `MarkdownTextViewCreationListener.cs`

**優點：**
- ? 自動觸發
- ? 即時處理

**缺點：**
- ? 會修改原始文件
- ? 可能影響編輯體驗
- ? 需要更複雜的邏輯來避免無限循環

---

### 方案 3: 整合到 Markdown 預覽（?? 推薦但需額外工作）

如果 Visual Studio 安裝了 Markdown 預覽擴展（如 Markdown Editor v2），可以整合到預覽管線。

**需要：**
1. 找到 VS 使用的 Markdown 預覽擴展
2. 查看其 API 文檔
3. 實作對應的擴展點

**參考擴展：**
- [Markdown Editor v2](https://marketplace.visualstudio.com/items?itemName=MadsKristensen.MarkdownEditor2)
- 需要查看其原始碼了解擴展點

---

## ?? 已建立的檔案

### 1. `ProcessMermaidAutoCommand.cs`
提供命令處理器，可從 **工具** 選單觸發。

**功能：**
- 取得當前編輯器內容
- 呼叫 `MarkdownMermaidInterceptor.BeforeRenderAsync()`
- 替換文件內容

### 2. `MermaidFromCSharpExtensionPackage.vsct`
定義 Visual Studio 命令。

**定義：**
- 命令 ID: `ProcessMermaidAutoCommandId`
- 位置：**工具** 選單
- 顯示文字：「處理 Mermaid Auto 區塊」

### 3. `MarkdownTextViewCreationListener.cs`
監聽 Markdown TextView 創建事件（可選用）。

---

## ?? 使用步驟

### 步驟 1: 完成專案設定

確保已添加必要的 NuGet 套件：

```xml
<PackageReference Include="Microsoft.VisualStudio.SDK" Version="17.0.32112.339" />
<PackageReference Include="Microsoft.VisualStudio.Shell.15.0" Version="17.0.31902.203" />
<PackageReference Include="Microsoft.VisualStudio.Text.UI" Version="17.0.0" />
<PackageReference Include="Microsoft.VisualStudio.Editor" Version="17.0.0" />
<PackageReference Include="Microsoft.VisualStudio.TextManager.Interop" Version="7.10.6071" />
```

### 步驟 2: 更新專案文件

確保 `.vsct` 文件被包含：

```xml
<VSCTCompile Include="MermaidFromCSharpExtensionPackage.vsct">
  <ResourceName>Menus.ctmenu</ResourceName>
</VSCTCompile>
```

### 步驟 3: 建置並執行

1. 建置專案
2. 按 F5 啟動實驗性 Visual Studio
3. 開啟 .md 文件
4. 輸入 mermaid-auto 區塊
5. 執行 **工具** > **處理 Mermaid Auto 區塊**

---

## ?? 替代方案：鍵盤快捷鍵

要添加快捷鍵，修改 `.vsct` 文件：

```xml
<KeyBindings>
  <KeyBinding guid="guidMermaidFromCSharpExtensionPackageCmdSet" 
              id="ProcessMermaidAutoCommandId" 
   editor="guidVSStd97" 
              key1="M" mod1="Control" key2="M" mod2="Control"/>
</KeyBindings>
```

這會設定 `Ctrl+M, Ctrl+M` 作為快捷鍵。

---

## ?? 範例使用

**輸入（在 .md 文件中）：**
````markdown
# 我的類別圖

```mermaid-auto
MyClassName
```
````

**執行命令後輸出：**
````markdown
# 我的類別圖

<pre><code class="language-mermaid">
classDiagram
    MyClassName <|-- SomeBaseClass
    MyClassName : +Method1()
  MyClassName : +Property1
</code></pre>
````

---

## ?? 進階：整合 Mermaid 渲染

如果要在預覽中實際顯示圖表，需要：

### 選項 A: 使用 Mermaid.js CDN

修改 `MermaidRendererService.cs`：

```csharp
public string RenderMermaidToHtml(string mermaidSyntax)
{
    var escaped = System.Net.WebUtility.HtmlEncode(mermaidSyntax);
    return $@"
<div class=""mermaid"">
{mermaidSyntax}
</div>
<script src=""https://cdn.jsdelivr.net/npm/mermaid/dist/mermaid.min.js""></script>
<script>mermaid.initialize({{startOnLoad:true}});</script>
";
}
```

### 選項 B: 使用 Mermaid CLI 生成圖片

需要安裝 `mermaid-cli` 並從 C# 呼叫。

---

## ? 常見問題

**Q: 為什麼 BeforeRenderAsync 沒有被自動呼叫？**

A: Visual Studio 沒有內建的 Markdown 渲染攔截器。您需要透過命令或事件監聽器手動觸發。

**Q: 可以做到即時預覽嗎？**

A: 可以，但需要：
1. 整合到特定的 Markdown 預覽擴展
2. 或建立自己的預覽視窗

**Q: 如何除錯？**

A: 在 `ProcessMermaidAutoCommand.Execute()` 中設定中斷點，按 F5 後在實驗性 VS 中執行命令。

---

## ?? 下一步建議

1. **短期（推薦）：** 使用命令方式，簡單有效
2. **中期：** 添加快捷鍵和工具列按鈕
3. **長期：** 整合到 Markdown 預覽擴展或建立自訂預覽視窗

---

**需要幫助？** 查看 Visual Studio 擴展範例：
- https://github.com/microsoft/VSSDK-Extensibility-Samples

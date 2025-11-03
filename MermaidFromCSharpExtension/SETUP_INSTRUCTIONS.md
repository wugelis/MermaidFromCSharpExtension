# MEF 服務註冊設定說明

## ?? 重要：請先完成此步驟

您的 VSIX 專案需要使用 MEF (Managed Extensibility Framework) 來註冊和解析服務。程式碼已經修改完成，但**您需要手動添加組件引用**。

---

## ? 快速解決方案

### 選項 1: 透過 Visual Studio UI（推薦）

1. **關閉 Visual Studio**（這很重要！）
2. 使用文字編輯器（如 Notepad++）打開：
   ```
   C:\Users\werge\source\repos\MermaidFromCSharpExtension\MermaidFromCSharpExtension\MermaidFromCSharpExtension.csproj
   ```

3. 找到這一行：
 ```xml
   <ItemGroup>
     <Reference Include="System" />
   </ItemGroup>
   ```

4. 修改為：
   ```xml
   <ItemGroup>
 <Reference Include="System" />
     <Reference Include="System.ComponentModel.Composition" />
   </ItemGroup>
   ```

5. 儲存檔案
6. 重新開啟 Visual Studio
7. 建置方案

### 選項 2: 透過 Visual Studio 參考管理員

1. 在 **方案總管** 中，右鍵點擊 `MermaidFromCSharpExtension` 專案
2. 選擇 **新增** > **參考...**
3. 在 **參考管理員** 對話框中：
   - 選擇左側的 **組件** > **Framework**
   - 在搜尋框中輸入 "Composition"
   - 勾選 `System.ComponentModel.Composition`
4. 點擊 **確定**
5. 執行 **建置** > **重建方案**

---

## ? 已完成的程式碼修改

所有必要的程式碼修改已經完成。以下是修改摘要：

### 1. `CSharpAnalyzerService.cs` ?
```csharp
[Export(typeof(CSharpAnalyzerService))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class CSharpAnalyzerService
```

**作用**: 將此服務標記為 MEF 可導出的單例服務

---

### 2. `MermaidRendererService.cs` ?
```csharp
[Export(typeof(MermaidRendererService))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class MermaidRendererService
```

**作用**: 將渲染服務標記為 MEF 可導出的單例服務

---

### 3. `MarkdownMermaidInterceptor.cs` ?
```csharp
[Export(typeof(MarkdownMermaidInterceptor))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class MarkdownMermaidInterceptor
{
    private readonly CSharpAnalyzerService _analyzerService;
    private readonly MermaidRendererService _rendererService;

    [ImportingConstructor]
public MarkdownMermaidInterceptor(
     CSharpAnalyzerService analyzerService, 
        MermaidRendererService rendererService)
{
        _analyzerService = analyzerService;
     _rendererService = rendererService;
    }
}
```

**作用**: 
- 標記攔截器為可導出服務
- 使用 `[ImportingConstructor]` 啟用依賴注入
- MEF 會自動解析並注入所需的服務

---

### 4. `MermaidFromCSharpExtensionPackage.cs` ?
```csharp
public sealed class MermaidFromCSharpExtensionPackage : AsyncPackage
{
    private CompositionContainer _compositionContainer;
    private MarkdownMermaidInterceptor _interceptor;

    protected override async Task InitializeAsync(
        CancellationToken cancellationToken, 
        IProgress<ServiceProgressData> progress)
    {
        await base.InitializeAsync(cancellationToken, progress);
        await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

        // 建立 MEF 容器並組合服務
      InitializeMefContainer();

        // 取得攔截器實例（依賴會自動注入）
        _interceptor = _compositionContainer.GetExportedValue<MarkdownMermaidInterceptor>();
    }

    private void InitializeMefContainer()
    {
        var catalog = new AssemblyCatalog(typeof(MermaidFromCSharpExtensionPackage).Assembly);
        _compositionContainer = new CompositionContainer(catalog);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
      _compositionContainer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

**作用**:
- 創建 MEF 容器
- 掃描當前組件中所有標記為 `[Export]` 的類型
- 組合並解析所有依賴關係
- 提供服務實例給 VSIX 使用

---

## ?? MEF 架構流程圖

```
┌─────────────────────────────────────────────────────┐
│ MermaidFromCSharpExtensionPackage.InitializeAsync() │
└────────────────────┬────────────────────────────────┘
     │
            ▼
       ┌───────────────────────┐
     │ InitializeMefContainer │
         └───────────┬───────────┘
       │
         ▼
      ┌──────────────────────────────┐
      │ AssemblyCatalog      │
      │ (掃描組件中的 [Export] 類型)  │
      └──────────┬───────────────────┘
│
      ▼
      ┌──────────────────────────────┐
      │ CompositionContainer  │
      │ (組合所有服務)       │
      └──────────┬───────────────────┘
            │
          ▼
   GetExportedValue<MarkdownMermaidInterceptor>()
                 │
   ├─→ [自動解析] CSharpAnalyzerService
     │
               └─→ [自動解析] MermaidRendererService
      
                 ▼
         ? 攔截器就緒，可以使用
```

---

## ?? 服務生命週期

| 服務 | 創建策略 | 生命週期 |
|------|---------|---------|
| `CSharpAnalyzerService` | `Shared` | VSIX 啟動時創建，結束時銷毀 |
| `MermaidRendererService` | `Shared` | VSIX 啟動時創建，結束時銷毀 |
| `MarkdownMermaidInterceptor` | `Shared` | VSIX 啟動時創建，結束時銷毀 |

---

## ?? 驗證步驟

完成引用添加後：

1. **重建方案**
   - 應該沒有編譯錯誤

2. **檢查輸出**
   - 建置應該成功
   - 沒有關於 `ComponentModel.Composition` 的錯誤

3. **執行 VSIX**
   - 按 F5 啟動實驗性 Visual Studio 實例
   - 您的擴展應該會被載入
   - 在 `InitializeAsync` 中設置斷點以驗證服務是否正確解析

---

## ?? 下一步：整合到 Markdown 編輯器

目前程式碼已經準備好 MEF 服務架構。要讓攔截器真正工作，您還需要：

1. **找到 Visual Studio Markdown 編輯器的擴展點**
   ```csharp
   // 在 InitializeAsync 中
   _interceptor = _compositionContainer.GetExportedValue<MarkdownMermaidInterceptor>();
   
   // TODO: 將 _interceptor 註冊到 VS Markdown 編輯器管線
   // 這取決於具體的 VS SDK API
   ```

2. **可能需要實作的介面**
   - `IMarkdownRendererInterceptor`（如果存在）
   - 或其他 Visual Studio 提供的 Markdown 擴展點

---

## ? 常見問題

**Q: 為什麼不能使用 `await GetServiceAsync(typeof(MarkdownMermaidInterceptor))`？**

A: 因為 `MarkdownMermaidInterceptor` 不是 Visual Studio 內建的服務，它是您自訂的型別。`GetServiceAsync` 只能獲取在 VS 服務容器中註冊的服務。MEF 容器是獨立的服務解析機制。

**Q: 我可以混合使用 VS 服務容器和 MEF 嗎？**

A: 可以！實際上很多 VSIX 擴展都這樣做。您可以：
- 使用 MEF 管理自己的服務
- 使用 `GetServiceAsync` 獲取 VS 提供的服務（如 `SVsSolution`、`DTE2` 等）

**Q: 如果建置還是失敗怎麼辦？**

A: 請確保：
1. 已經正確添加 `System.ComponentModel.Composition` 引用
2. 關閉並重新開啟 Visual Studio
3. 清理並重建方案（**建置** > **清理方案**，然後 **重建方案**）

---

## ?? 相關資源

- [MEF (Managed Extensibility Framework)](https://docs.microsoft.com/dotnet/framework/mef/)
- [Visual Studio SDK Documentation](https://docs.microsoft.com/visualstudio/extensibility/)
- [VSIX 專案範例](https://github.com/microsoft/VSSDK-Extensibility-Samples)

---

**完成以上步驟後，您的 MEF 服務註冊就完成了！** ??

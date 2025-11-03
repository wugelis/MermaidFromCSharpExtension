# ? 快速修復指南

## 問題
無法在 `MermaidFromCSharpExtensionPackage` 中使用 MEF 服務。

## 解決方案

### ?? 方法 1: 自動腳本（最快）

1. **關閉 Visual Studio**
2. 開啟 PowerShell
3. 執行：
   ```powershell
   cd "C:\Users\werge\source\repos\MermaidFromCSharpExtension\MermaidFromCSharpExtension"
   .\AddMEFReference.ps1
   ```
4. 重新開啟 Visual Studio
5. 重建方案

### ?? 方法 2: 手動添加（如果腳本失敗）

1. **關閉 Visual Studio**
2. 用文字編輯器開啟 `MermaidFromCSharpExtension.csproj`
3. 找到：
   ```xml
   <Reference Include="System" />
   ```
4. 改為：
   ```xml
   <Reference Include="System" />
   <Reference Include="System.ComponentModel.Composition" />
   ```
5. 儲存並重新開啟 Visual Studio

---

## ? 已修改的檔案

所有程式碼已經更新完成，只差一個組件引用：

- ? `CSharpAnalyzerService.cs` - 已添加 MEF Export
- ? `MermaidRendererService.cs` - 已添加 MEF Export  
- ? `MarkdownMermaidInterceptor.cs` - 已添加 MEF Export 和 ImportingConstructor
- ? `MermaidFromCSharpExtensionPackage.cs` - 已實作 MEF 容器
- ? `MermaidFromCSharpExtension.csproj` - **需要添加引用**

---

## ?? 詳細說明

請參閱 `SETUP_INSTRUCTIONS.md` 以了解：
- MEF 架構詳解
- 服務生命週期
- 流程圖
- 故障排除

---

## ?? 需要幫助？

如果上述方法都不行：

1. 檢查 `SETUP_INSTRUCTIONS.md`
2. 確保 Visual Studio 已完全關閉
3. 嘗試清理並重建方案

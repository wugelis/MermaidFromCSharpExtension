# ?? 完整設定步驟

## ? 目前狀況

您的程式碼已經準備好了！現在只需要完成以下設定步驟。

---

## ?? 步驟 1: 添加必要的 NuGet 套件

在 Visual Studio 中，開啟 **套件管理器主控台**（工具 > NuGet 套件管理員 > 套件管理器主控台）：

```powershell
Install-Package Microsoft.VisualStudio.Shell.15.0 -Version 17.0.31902.203
Install-Package Microsoft.VisualStudio.Text.UI -Version 17.0.0
Install-Package Microsoft.VisualStudio.Editor -Version 17.0.0
Install-Package Microsoft.VisualStudio.TextManager.Interop -Version 7.10.6071
```

**或使用 NuGet UI：**

1. 右鍵點擊專案 > **管理 NuGet 套件**
2. 搜尋並安裝：
   - `Microsoft.VisualStudio.Shell.15.0`
   - `Microsoft.VisualStudio.Text.UI`
   - `Microsoft.VisualStudio.Editor`
   - `Microsoft.VisualStudio.TextManager.Interop`

---

## ?? 步驟 2: 更新專案文件

需要將 `.vsct` 文件添加到專案編譯中。

### 選項 A: 使用 Visual Studio UI

1. 在**方案總管**中，右鍵點擊 `MermaidFromCSharpExtensionPackage.vsct`
2. 選擇 **屬性**
3. 設定：
   - **建置動作**: `VSCTCompile`
   - **複製到輸出目錄**: `不要複製`

### 選項 B: 手動編輯 .csproj

關閉 Visual Studio，編輯 `MermaidFromCSharpExtension.csproj`，添加：

```xml
<ItemGroup>
  <VSCTCompile Include="MermaidFromCSharpExtensionPackage.vsct">
    <ResourceName>Menus.ctmenu</ResourceName>
  </VSCTCompile>
</ItemGroup>
```

在 `<ItemGroup>` 區段中（與其他 `<Compile>` 項目分開）。

---

## ??? 步驟 3: 添加命令圖示（可選）

創建一個簡單的圖示檔案：

1. 在專案中創建 `Resources` 資料夾
2. 添加一個 16x16 的 PNG 圖片，命名為 `ProcessMermaidAutoCommand.png`
3. 或暫時修改 `.vsct` 移除圖示引用（見下方）

### 暫時移除圖示（如果不想添加圖示）

編輯 `MermaidFromCSharpExtensionPackage.vsct`，將：

```xml
<Button guid="guidMermaidFromCSharpExtensionPackageCmdSet" id="ProcessMermaidAutoCommandId" priority="0x0100" type="Button">
  <Parent guid="guidMermaidFromCSharpExtensionPackageCmdSet" id="MyMenuGroup" />
  <Icon guid="guidImages" id="bmpPic1" />  <!-- 刪除這行 -->
  <Strings>
    <ButtonText>處理 Mermaid Auto 區塊</ButtonText>
  </Strings>
</Button>
```

改為：

```xml
<Button guid="guidMermaidFromCSharpExtensionPackageCmdSet" id="ProcessMermaidAutoCommandId" priority="0x0100" type="Button">
  <Parent guid="guidMermaidFromCSharpExtensionPackageCmdSet" id="MyMenuGroup" />
  <Strings>
    <ButtonText>處理 Mermaid Auto 區塊</ButtonText>
  </Strings>
</Button>
```

並刪除 `<Bitmaps>` 區段。

---

## ?? 步驟 4: 解決 System.ComponentModel.Composition 參考問題

### 方法 1: 在 Visual Studio UI 中添加

1. 右鍵點擊專案 > **加入** > **參考**
2. 選擇 **組件** > **Framework**
3. 勾選 `System.ComponentModel.Composition`
4. 點擊 **確定**

### 方法 2: 使用 NuGet 套件

```powershell
Install-Package System.ComponentModel.Composition -Version 4.7.0
```

### 方法 3: 手動編輯專案文件

關閉 VS，編輯 `.csproj`，確保有：

```xml
<ItemGroup>
  <Reference Include="System" />
  <Reference Include="System.ComponentModel.Composition" />
</ItemGroup>
```

---

## ?? 步驟 5: 重新載入並建置

1. **關閉所有檔案**
2. 在方案總管中，右鍵點擊專案 > **卸載專案**
3. 右鍵點擊專案 > **重新載入專案**
4. **建置** > **重建方案**

---

## ?? 步驟 6: 測試

1. 按 **F5** 啟動實驗性 Visual Studio
2. 在實驗性 VS 中，建立或開啟一個 `.md` 文件
3. 輸入：

````markdown
# 測試 Mermaid Auto

```mermaid-auto
TestClass
```
````

4. 點擊 **工具** 選單
5. 應該會看到 **處理 Mermaid Auto 區塊** 命令
6. 點擊執行

---

## ? 常見錯誤排除

### 錯誤 1: "找不到 ExportAttribute"

**原因：** 缺少 `System.ComponentModel.Composition` 引用

**解決：** 執行步驟 4

---

### 錯誤 2: "找不到 IWpfTextView"

**原因：** 缺少 VS Editor NuGet 套件

**解決：** 執行步驟 1

---

### 錯誤 3: ".vsct 文件未被編譯"

**原因：** 專案文件中缺少 VSCTCompile 項目

**解決：** 執行步驟 2

---

### 錯誤 4: "工具選單中沒有看到命令"

**可能原因：**
1. `.vsct` 文件編譯失敗
2. Package GUID 不匹配
3. 實驗性實例的註冊表快取

**解決：**
1. 檢查建置輸出是否有 .vsct 相關錯誤
2. 執行：`devenv /resetSettings` 或 `devenv /rootsuffix Exp /resetSettings`
3. 清理並重建方案

---

## ?? 專案文件結構檢查清單

確保您的專案包含以下檔案：

- ? `MermaidFromCSharpExtensionPackage.cs`
- ? `MarkdownMermaidInterceptor.cs`
- ? `CSharpAnalyzerService.cs`
- ? `MermaidRendererService.cs`
- ? `ProcessMermaidAutoCommand.cs`
- ? `MermaidFromCSharpExtensionPackage.vsct`
- ? `MarkdownTextViewCreationListener.cs` (可選)
- ? `source.extension.vsixmanifest`

---

## ?? 驗證成功

如果一切正常，您應該能夠：

1. ? 專案無編譯錯誤
2. ? F5 啟動實驗性 VS
3. ? 在**工具**選單看到新命令
4. ? 在 .md 文件中執行命令
5. ? mermaid-auto 區塊被替換

---

## ?? 需要幫助？

如果遇到問題：

1. 檢查**輸出**視窗的建置訊息
2. 檢查**錯誤清單**
3. 查看 `MARKDOWN_INTEGRATION_GUIDE.md` 了解架構
4. 在 GitHub 建立 Issue

---

**完成所有步驟後，您的擴展就可以使用了！** ??

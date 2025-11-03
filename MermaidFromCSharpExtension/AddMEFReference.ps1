# AddMEFReference.ps1
# 此腳本會自動添加 System.ComponentModel.Composition 引用到專案文件

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  MEF 引用自動添加腳本" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$projPath = "$PSScriptRoot\MermaidFromCSharpExtension.csproj"

if (-not (Test-Path $projPath)) {
    Write-Host "? 錯誤：找不到專案文件 $projPath" -ForegroundColor Red
    exit 1
}

Write-Host "?? 專案文件: $projPath" -ForegroundColor Green

# 檢查專案文件是否被鎖定
try {
    $fileStream = [System.IO.File]::Open($projPath, 'Open', 'ReadWrite', 'None')
  $fileStream.Close()
    $fileStream.Dispose()
} catch {
Write-Host "? 錯誤：專案文件被鎖定。請關閉 Visual Studio 後再執行此腳本。" -ForegroundColor Red
    exit 1
}

Write-Host "? 專案文件未被鎖定" -ForegroundColor Green
Write-Host ""

# 讀取專案文件
Write-Host "?? 讀取專案文件..." -ForegroundColor Yellow
$content = Get-Content $projPath -Raw -Encoding UTF8

# 檢查是否已存在引用
if ($content -match 'Reference Include="System\.ComponentModel\.Composition"') {
    Write-Host "? System.ComponentModel.Composition 引用已存在" -ForegroundColor Green
    Write-Host ""
    Write-Host "無需進行修改。請在 Visual Studio 中建置專案。" -ForegroundColor Cyan
    exit 0
}

Write-Host "? 添加 System.ComponentModel.Composition 引用..." -ForegroundColor Yellow

# 創建備份
$backupPath = "$projPath.backup"
Copy-Item $projPath $backupPath -Force
Write-Host "? 已創建備份: $backupPath" -ForegroundColor Green

# 添加引用
$pattern = '(<Reference Include="System" />)'
$replacement = '$1`n <Reference Include="System.ComponentModel.Composition" />'
$newContent = $content -replace $pattern, $replacement

# 檢查是否成功替換
if ($newContent -eq $content) {
    Write-Host "? 錯誤：無法找到替換目標。專案文件格式可能不符合預期。" -ForegroundColor Red
    Write-Host ""
 Write-Host "請手動編輯專案文件，在 <Reference Include=`"System`" /> 後添加：" -ForegroundColor Yellow
    Write-Host "    <Reference Include=`"System.ComponentModel.Composition`" />" -ForegroundColor White
    exit 1
}

# 儲存修改後的內容
try {
    Set-Content -Path $projPath -Value $newContent -Encoding UTF8 -NoNewline
    Write-Host "? 成功添加引用" -ForegroundColor Green
} catch {
    Write-Host "? 錯誤：無法寫入專案文件" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  ? 完成！" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "下一步：" -ForegroundColor Cyan
Write-Host "  1. 在 Visual Studio 中開啟方案" -ForegroundColor White
Write-Host "  2. 如果提示重新載入專案，請點擊 '全部重新載入'" -ForegroundColor White
Write-Host "  3. 執行 '建置' > '重建方案'" -ForegroundColor White
Write-Host ""
Write-Host "如果遇到問題，可以從備份還原：" -ForegroundColor Yellow
Write-Host "  Copy-Item '$backupPath' '$projPath' -Force" -ForegroundColor Gray
Write-Host ""

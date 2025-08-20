Write-Host "正在构建泰拉瑞亚模组..." -ForegroundColor Green

# 检查tModLoader路径
$tMLPath = "${env:ProgramFiles(x86)}\Steam\steamapps\common\tModLoader"
if (-not (Test-Path "$tMLPath\tModLoader.exe")) {
    Write-Host "错误：未找到tModLoader，请确保已安装tModLoader" -ForegroundColor Red
    Read-Host "按任意键继续"
    exit 1
}

Write-Host "找到tModLoader: $tMLPath" -ForegroundColor Yellow

# 构建项目
Write-Host "正在编译项目..." -ForegroundColor Yellow
dotnet build -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "构建失败！" -ForegroundColor Red
    Read-Host "按任意键继续"
    exit 1
}

Write-Host "构建成功！" -ForegroundColor Green
Write-Host "模组文件位于: bin\Release\net6.0\TerrariaMod.tmod" -ForegroundColor Cyan

Read-Host "按任意键继续"

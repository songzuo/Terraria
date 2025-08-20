Write-Host "=== tModLoader 设置向导 ===" -ForegroundColor Green
Write-Host ""

# 查找tModLoader安装路径
Write-Host "正在查找tModLoader安装路径..." -ForegroundColor Yellow

$possiblePaths = @(
    "${env:ProgramFiles(x86)}\Steam\steamapps\common\tModLoader",
    "${env:ProgramFiles}\Steam\steamapps\common\tModLoader",
    "${env:USERPROFILE}\AppData\Local\Programs\tModLoader",
    "${env:ProgramFiles}\tModLoader"
)

$tMLPath = $null
foreach ($path in $possiblePaths) {
    if (Test-Path "$path\tModLoader.exe") {
        $tMLPath = $path
        Write-Host "找到tModLoader: $tMLPath" -ForegroundColor Green
        break
    }
}

if (-not $tMLPath) {
    Write-Host "未找到tModLoader安装路径！" -ForegroundColor Red
    Write-Host "请确保已安装tModLoader，或者手动指定安装路径。" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "可能的安装位置：" -ForegroundColor Cyan
    foreach ($path in $possiblePaths) {
        Write-Host "  - $path" -ForegroundColor Gray
    }
    Write-Host ""
    $manualPath = Read-Host "请输入tModLoader安装路径（或按Enter跳过）"
    if ($manualPath -and (Test-Path "$manualPath\tModLoader.exe")) {
        $tMLPath = $manualPath
        Write-Host "使用手动指定的路径: $tMLPath" -ForegroundColor Green
    } else {
        Write-Host "无法找到tModLoader，请手动配置项目文件。" -ForegroundColor Red
        exit 1
    }
}

# 更新项目文件
Write-Host ""
Write-Host "正在更新项目文件..." -ForegroundColor Yellow

$projectFile = "TerrariaMod.csproj"
$projectContent = Get-Content $projectFile -Raw

# 检查是否已经有tModLoader引用
if ($projectContent -match "tModLoader\.dll") {
    Write-Host "项目文件已包含tModLoader引用，正在更新路径..." -ForegroundColor Yellow
    $projectContent = $projectContent -replace '\\tModLoader\.dll"', "\tModLoader.dll`""
    $projectContent = $projectContent -replace '\\Terraria\.exe"', "\Terraria.exe`""
} else {
    Write-Host "添加tModLoader引用到项目文件..." -ForegroundColor Yellow
    $referenceSection = @"

  <ItemGroup>
    <Reference Include="tModLoader">
      <HintPath>$tMLPath\tModLoader.dll</HintPath>
    </Reference>
    <Reference Include="Terraria">
      <HintPath>$tMLPath\Terraria.exe</HintPath>
    </Reference>
  </ItemGroup>
</Project>
"@
    $projectContent = $projectContent -replace '</Project>', $referenceSection
}

Set-Content $projectFile $projectContent -Encoding UTF8
Write-Host "项目文件更新完成！" -ForegroundColor Green

# 尝试编译
Write-Host ""
Write-Host "正在编译项目..." -ForegroundColor Yellow
dotnet build

if ($LASTEXITCODE -eq 0) {
    Write-Host "编译成功！" -ForegroundColor Green
    Write-Host ""
    Write-Host "=== 下一步操作 ===" -ForegroundColor Cyan
    Write-Host "1. 使用tModLoader构建工具生成.tmod文件：" -ForegroundColor White
    Write-Host "   `"$tMLPath\tModLoader.exe`" -build" -ForegroundColor Gray
    Write-Host ""
    Write-Host "2. 将生成的.tmod文件复制到：" -ForegroundColor White
    Write-Host "   $env:USERPROFILE\Documents\My Games\Terraria\tModLoader\Mods\" -ForegroundColor Gray
    Write-Host ""
    Write-Host "3. 启动tModLoader并启用您的模组" -ForegroundColor White
} else {
    Write-Host "编译失败！请检查错误信息。" -ForegroundColor Red
    Write-Host "可能需要手动配置tModLoader引用。" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "按任意键退出..." -ForegroundColor Gray
Read-Host

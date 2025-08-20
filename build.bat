@echo off
echo 正在构建泰拉瑞亚模组...

REM 检查tModLoader路径
if not exist "%ProgramFiles(x86)%\Steam\steamapps\common\tModLoader\tModLoader.exe" (
    echo 错误：未找到tModLoader，请确保已安装tModLoader
    pause
    exit /b 1
)

REM 设置tModLoader路径
set tMLPath=%ProgramFiles(x86)%\Steam\steamapps\common\tModLoader

REM 构建项目
echo 正在编译项目...
dotnet build -c Release

if errorlevel 1 (
    echo 构建失败！
    pause
    exit /b 1
)

echo 构建成功！
echo 模组文件位于: bin\Release\net6.0\TerrariaMod.tmod

pause

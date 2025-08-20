@echo off
echo ========================================
echo 收割者武器模组构建工具
echo ========================================
echo.

echo 正在构建模组...
"D:\steam\steamapps\common\tModLoader\tModLoader.exe" -build

if errorlevel 1 (
    echo.
    echo 构建失败！请检查错误信息。
    pause
    exit /b 1
)

echo.
echo 构建成功！
echo.

echo 正在查找生成的模组文件...
if exist "bin\Release\net6.0\TerrariaMod.tmod" (
    echo 找到模组文件: bin\Release\net6.0\TerrariaMod.tmod
    set MODFILE=bin\Release\net6.0\TerrariaMod.tmod
) else if exist "bin\Debug\net6.0\TerrariaMod.tmod" (
    echo 找到模组文件: bin\Debug\net6.0\TerrariaMod.tmod
    set MODFILE=bin\Debug\net6.0\TerrariaMod.tmod
) else (
    echo 未找到模组文件！
    pause
    exit /b 1
)

echo.
echo 是否要自动复制模组文件到Mods目录？(Y/N)
set /p choice=
if /i "%choice%"=="Y" (
    echo 正在复制模组文件...
    copy "%MODFILE%" "%USERPROFILE%\Documents\My Games\Terraria\tModLoader\Mods\"
    if errorlevel 1 (
        echo 复制失败！请手动复制文件。
    ) else (
        echo 复制成功！
        echo 模组文件已复制到: %USERPROFILE%\Documents\My Games\Terraria\tModLoader\Mods\
    )
)

echo.
echo ========================================
echo 构建完成！
echo ========================================
echo.
echo 下一步操作：
echo 1. 启动tModLoader
echo 2. 在模组列表中启用"TerrariaMod"模组
echo 3. 进入游戏，在工作台制作"收割者"武器
echo.
pause

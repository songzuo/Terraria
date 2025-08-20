@echo off
echo 正在部署到tModLoader...

set TML_PATH=C:\Users\Administrator\Documents\My Games\Terraria\tModLoader\ModSources
set MOD_NAME=TerrariaMod

echo 清理目标目录...
if exist "%TML_PATH%\%MOD_NAME%" rmdir /s /q "%TML_PATH%\%MOD_NAME%"

echo 创建目标目录...
mkdir "%TML_PATH%\%MOD_NAME%"

echo 复制源代码文件...
xcopy "*.cs" "%TML_PATH%\%MOD_NAME%\" /s /y
xcopy "*.csproj" "%TML_PATH%\%MOD_NAME%\" /y

echo 复制文件夹...
xcopy "Systems" "%TML_PATH%\%MOD_NAME%\Systems\" /s /e /y
xcopy "DamageTypes" "%TML_PATH%\%MOD_NAME%\DamageTypes\" /s /e /y
xcopy "UI" "%TML_PATH%\%MOD_NAME%\UI\" /s /e /y
xcopy "Items" "%TML_PATH%\%MOD_NAME%\Items\" /s /e /y
xcopy "Localization" "%TML_PATH%\%MOD_NAME%\Localization\" /s /e /y
xcopy "Assets" "%TML_PATH%\%MOD_NAME%\Assets\" /s /e /y

echo 部署完成！
echo 现在可以在tModLoader中编译和测试了。
pause


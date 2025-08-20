# tModLoader 部署指南

## 🎯 目标
将"收割者"武器模组部署到tModLoader中，使其可以在泰拉瑞亚游戏中正常使用。

## 📋 前置要求

### 1. 安装tModLoader
确保您已经安装了tModLoader：
- 从Steam商店安装tModLoader
- 或者从官方网站下载：https://tmodloader.net/

### 2. 找到tModLoader安装路径
tModLoader通常安装在以下位置之一：
- `C:\Program Files (x86)\Steam\steamapps\common\tModLoader\`
- `C:\Program Files\Steam\steamapps\common\tModLoader\`
- 或者您自定义的安装路径

## 🔧 配置步骤

### 步骤1: 更新项目文件
将以下内容添加到 `TerrariaMod.csproj` 文件中：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <AssemblyName>TerrariaMod</AssemblyName>
    <RootNamespace>TerrariaMod</RootNamespace>
    <Version>1.0.0</Version>
    <Authors>您的名字</Authors>
    <Company>您的公司</Company>
    <Product>我的泰拉瑞亚模组</Product>
    <Description>一个自定义的泰拉瑞亚模组</Description>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="tModLoader.CodeAssist" Version="0.1.*" />
  </ItemGroup>
  
  <ItemGroup>
    <Reference Include="tModLoader">
      <HintPath>您的tModLoader路径\tModLoader.dll</HintPath>
    </Reference>
    <Reference Include="Terraria">
      <HintPath>您的tModLoader路径\Terraria.exe</HintPath>
    </Reference>
  </ItemGroup>
</Project>
```

**重要**: 将"您的tModLoader路径"替换为实际的tModLoader安装路径。

### 步骤2: 删除重复文件
删除 `ReaperSword_tModLoader.cs` 文件，因为我们已经将内容合并到 `ReaperSword.cs` 中。

### 步骤3: 编译项目
运行以下命令编译项目：
```bash
dotnet build
```

### 步骤4: 使用tModLoader构建工具
如果编译成功，使用tModLoader的构建工具：
```bash
# 方法1: 使用tModLoader.exe
"您的tModLoader路径\tModLoader.exe" -build

# 方法2: 使用tModLoader的批处理文件
"您的tModLoader路径\build.bat"
```

## 📁 文件结构
确保您的项目结构如下：
```
TerrariaMod/
├── TerrariaMod.cs              # 主模组类
├── TerrariaMod.csproj          # 项目文件
├── build.txt                   # 模组信息
├── Items/
│   └── ReaperSword.cs          # 武器类
└── Assets/
    └── Items/
        └── ReaperSword.png     # 材质文件（可选）
```

## 🎮 在游戏中使用

### 1. 安装模组
1. 将生成的 `.tmod` 文件复制到 `Documents\My Games\Terraria\tModLoader\Mods\` 目录
2. 启动tModLoader
3. 在模组列表中启用您的模组

### 2. 制作武器
在游戏中：
1. 收集15个铁锭和10个木材
2. 在工作台制作"收割者"武器
3. 装备武器并享受游戏！

## 🔍 故障排除

### 编译错误
**问题**: 找不到Terraria或tModLoader引用
**解决**: 
1. 确认tModLoader安装路径正确
2. 检查项目文件中的路径设置
3. 确保tModLoader.dll和Terraria.exe文件存在

### 模组加载失败
**问题**: 模组无法在游戏中加载
**解决**:
1. 检查.tmod文件是否正确生成
2. 确认模组文件放在正确的目录
3. 查看tModLoader的错误日志

### 武器不显示
**问题**: 武器在游戏中不可见
**解决**:
1. 检查材质文件是否存在且命名正确
2. 确认制作配方设置正确
3. 验证模组是否正确启用

## 📞 获取帮助

如果遇到问题：
1. 检查tModLoader官方文档：https://github.com/tModLoader/tModLoader/wiki
2. 查看tModLoader社区论坛
3. 确认您的tModLoader版本是最新的

## ✅ 完成检查清单
- [ ] tModLoader已正确安装
- [ ] 项目文件路径配置正确
- [ ] 代码编译成功
- [ ] .tmod文件生成成功
- [ ] 模组在游戏中正常加载
- [ ] 武器可以正常制作和使用

**🎉 完成这些步骤后，您的"收割者"武器就可以在泰拉瑞亚中使用了！**

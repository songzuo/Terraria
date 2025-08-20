# tModLoader 最新版本 API 参考

## 🎯 目标
解决低版本API写法问题，使用最新版本的tModLoader API

## 📚 最新版本API规范

### 1. TooltipLine API
```csharp
// ❌ 旧版本写法（已弃用）
new TooltipLine(Mod, "Name", "Text", Color.Gray)

// ✅ 新版本写法（正确）
var line = new TooltipLine(Mod, "Name", "Text");
line.OverrideColor = Color.Gray;
tooltips.Add(line);
```

### 2. StatModifier API
```csharp
// ❌ 旧版本写法（已弃用）
damage = StatModifier.Zero;

// ✅ 新版本写法（正确）
damage = new StatModifier(0f, 0f, 0f, 0f);
// 或者
damage = StatModifier.Default; // 1x倍率
```

### 3. 本地化API
```csharp
// ❌ 旧版本写法（已弃用）
DisplayName.SetDefault("物品名称");
Tooltip.SetDefault("物品描述");

// ✅ 新版本写法（正确）
// 使用 .hjson 文件进行本地化
```

### 4. 方法签名更新
```csharp
// ❌ 旧版本写法
public override void OnHitNPC(Player player, NPC target, int damage, float knockback, bool crit)

// ✅ 新版本写法
public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
```

### 5. 项目文件配置
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <AssemblyName>YourModName</AssemblyName>
    <RootNamespace>YourModName</RootNamespace>
    <ModSide>Both</ModSide>
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="tModLoader.CodeAssist" Version="0.1.*" />
  </ItemGroup>
</Project>
```

## 🔧 修复当前代码

### 修复TooltipLine
```csharp
public override void ModifyTooltips(List<TooltipLine> tooltips)
{
    var player = Main.LocalPlayer;
    var systemPlayer = player.GetModPlayer<SystemPlayer>();
    
    if (systemPlayer.CurrentSystem == SystemType.Cultivation)
    {
        tooltips.Add(new TooltipLine(Mod, "CultivationEffect", "修仙体系装备效果："));
        tooltips.Add(new TooltipLine(Mod, "CultivationDefense", "  +3 防御力"));
        tooltips.Add(new TooltipLine(Mod, "CultivationMana", "  +20 魔法上限"));
    }
    else
    {
        var invalidLine = new TooltipLine(Mod, "InvalidSystem", "非修仙体系，装备无效");
        invalidLine.OverrideColor = Color.Gray;
        tooltips.Add(invalidLine);
    }
}
```

### 修复StatModifier
```csharp
public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
{
    base.ModifyWeaponDamage(item, ref damage);
    
    if (item.ModItem != null && item.ModItem is ISystemItem systemItem)
    {
        if (systemItem.RequiredSystem != CurrentSystem)
        {
            // 新版本写法
            damage = new StatModifier(0f, 0f, 0f, 0f);
            Main.NewText($"非{GetSystemName(CurrentSystem)}体系武器，伤害无效", Color.Red);
        }
        else
        {
            Main.NewText($"{GetSystemName(systemItem.RequiredSystem)}体系武器，伤害正常", Color.Green);
        }
    }
}
```

## 📝 最佳实践

### 1. 始终使用最新API
- 避免使用已弃用的方法
- 使用 `.hjson` 文件进行本地化
- 使用正确的构造函数签名

### 2. 错误处理
```csharp
// 检查API版本兼容性
#if TML_2022_09
    // 新版本代码
#else
    // 旧版本兼容代码
#endif
```

### 3. 文档参考
- 官方Wiki: https://github.com/tModLoader/tModLoader/wiki
- API文档: https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide

## ✅ 验证方法

### 1. 编译检查
```bash
dotnet build
```

### 2. 运行时检查
- 模组正常加载
- 物品正常显示
- 功能正常工作

### 3. 版本兼容性
- 确保与当前tModLoader版本兼容
- 测试在不同版本中的表现

## 🚀 总结

使用最新版本的API可以：
- ✅ 避免编译错误
- ✅ 提高代码质量
- ✅ 确保长期兼容性
- ✅ 获得更好的性能

记住：**始终使用最新版本的API写法！**


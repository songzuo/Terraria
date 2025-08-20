# 收割者武器 - 使用说明

## 概述
这是一个名为"收割者"的泰拉瑞亚武器模组，包含了一把具有特殊效果的近战剑。

## 文件说明

### 1. ReaperSword.cs
- **用途**: 简化的武器类，用于演示和测试
- **功能**: 包含武器的基本属性和功能演示
- **编译**: 可以在没有tModLoader的环境中编译

### 2. ReaperSword_tModLoader.cs
- **用途**: 完整的tModLoader武器类
- **功能**: 包含所有tModLoader特定的功能
- **使用**: 在真正的tModLoader环境中使用

### 3. WeaponDemo.cs
- **用途**: 演示程序
- **功能**: 展示武器的各种功能
- **运行**: 可以独立运行来测试武器功能

## 武器属性

### 基础属性
- **名称**: 收割者
- **类型**: 近战武器（剑）
- **伤害**: 45
- **击退**: 6
- **使用时间**: 20
- **稀有度**: 蓝色
- **价值**: 5金币
- **自动重复**: 是

### 特殊效果
1. **血液粒子效果**: 攻击时有30%概率产生血液粒子
2. **流血效果**: 击中敌人时添加5秒流血效果
3. **暴击支持**: 支持暴击机制

### 制作配方
- **材料**: 15个铁锭 + 10个木材
- **制作地点**: 工作台

## 使用方法

### 方法1: 使用简化版本（当前可用）
1. 编译项目：`dotnet build`
2. 运行演示：查看WeaponDemo.cs的输出

### 方法2: 使用完整tModLoader版本
1. 确保已安装tModLoader
2. 将ReaperSword_tModLoader.cs重命名为ReaperSword.cs
3. 使用tModLoader的构建工具构建模组
4. 将生成的.tmod文件放入tModLoader的Mods文件夹

## 材质文件
为了完整的视觉效果，您需要：
1. 创建名为"ReaperSword.png"的PNG图像文件
2. 图像尺寸：40x40像素
3. 放置位置：TerrariaMod/Assets/Items/ReaperSword.png
4. 透明背景

## 技术细节

### 类结构
```csharp
public class ReaperSword : ModItem
{
    // 静态属性设置
    public override void SetStaticDefaults()
    
    // 默认属性设置
    public override void SetDefaults()
    
    // 制作配方
    public override void AddRecipes()
    
    // 近战特效
    public override void MeleeEffects(Player player, Rectangle hitbox)
    
    // 击中NPC效果
    public override void OnHitNPC(Player player, NPC target, int damage, float knockBack, bool crit)
}
```

### 关键方法
- `SetStaticDefaults()`: 设置显示名称和工具提示
- `SetDefaults()`: 设置武器的基础属性
- `AddRecipes()`: 定义制作配方
- `MeleeEffects()`: 处理近战攻击特效
- `OnHitNPC()`: 处理击中NPC时的特殊效果

## 故障排除

### 编译错误
- 确保使用正确的.NET版本（net6.0）
- 检查命名空间是否正确（TerrariaMod.Items）

### 游戏中的问题
- 确保模组文件正确放置在Mods文件夹
- 检查材质文件是否存在且命名正确
- 验证tModLoader版本兼容性

## 扩展功能
您可以轻松修改以下属性来自定义武器：
- 伤害值（Item.damage）
- 击退力（Item.knockBack）
- 使用时间（Item.useTime）
- 稀有度（Item.rare）
- 特效概率和持续时间
- 制作配方材料

## 支持
如果您遇到任何问题，请检查：
1. tModLoader是否正确安装
2. 项目文件配置是否正确
3. 所有必要的引用是否存在

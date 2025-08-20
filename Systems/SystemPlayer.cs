using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TerrariaMod.Systems;
using TerrariaMod.UI;
using TerrariaMod.DamageTypes;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic; // Added for List
using Terraria.ID;

namespace TerrariaMod.Systems
{
    public class SystemPlayer : ModPlayer
    {
        public SystemType CurrentSystem = SystemType.None;
        public float CrossSystemEnergy = 0f;
        public const float MaxCrossSystemEnergy = 100f;
        public bool HasUniversalBuff = false;
        public int UniversalBuffTimer = 0; // 全能Buff持续时间计时器
        public const int UniversalBuffDuration = 600; // 10秒 (60帧/秒 * 10秒)
        
        // 重修后保留的属性
        public float RetainedHealth = 0f;
        public float RetainedMana = 0f;
        public float RetainedDefense = 0f;
        
        // 死亡空间系统
        public bool HasDeathStorage = false; // 是否有死亡空间物品
        public List<Item> DeathStorageItems = new List<Item>(); // 死亡空间中的物品
        
        // 重修UI状态
        public bool ShowResetConfirmUI = false; // 是否显示重修确认界面
        public bool ShowSystemSelectUI = false; // 是否显示体系选择界面
        
        // 初始化玩家数据
        public override void OnEnterWorld()
        {
            base.OnEnterWorld();
            
            // 确保新玩家不会一开始就有全能状态
            if (CrossSystemEnergy >= MaxCrossSystemEnergy && !HasUniversalBuff)
            {
                CrossSystemEnergy = 0f;
                HasUniversalBuff = false;
                UniversalBuffTimer = 0;
            }
        }
        
        public override void ResetEffects()
        {
            // 重置临时效果
            // 重置消息控制变量，这样当装备改变时能重新显示消息
        }
        
        // 重修功能解锁条件：穿戴一件模组装备
        public bool CanResetCareer()
        {
            // 检查是否穿戴了模组装备
            for (int i = 0; i < Player.armor.Length; i++)
            {
                if (!Player.armor[i].IsAir && Player.armor[i].ModItem != null)
                {
                    return true; // 穿戴了模组装备，可以重修
                }
            }
            
            // 检查时装栏
            for (int i = 0; i < Player.miscDyes.Length; i++)
            {
                if (!Player.miscDyes[i].IsAir && Player.miscDyes[i].ModItem != null)
                {
                    return true;
                }
            }
            
            // 检查饰品栏
            for (int i = 0; i < Player.miscEquips.Length; i++)
            {
                if (!Player.miscEquips[i].IsAir && Player.miscEquips[i].ModItem != null)
                {
                    return true;
                }
            }
            
            return false; // 没有穿戴模组装备，不能重修
        }
        
        // 异界能量攻击计数器
        public int CrossSystemAttackCount = 0;
        public const int CrossSystemAttacksNeeded = 100; // 需要攻击100次
        
        // 添加异界能量（通过攻击次数）
        public void AddCrossSystemEnergyByAttack()
        {
            CrossSystemAttackCount++;
            
            // 每攻击一次增加1点能量
            float energyPerAttack = MaxCrossSystemEnergy / CrossSystemAttacksNeeded; // 100次攻击满能量
            AddCrossSystemEnergy(energyPerAttack);
            
            // 显示攻击进度（可选，避免刷屏）
            if (CrossSystemAttackCount % 10 == 0) // 每10次攻击显示一次
            {
                Main.NewText($"异界能量进度: {CrossSystemAttackCount}/{CrossSystemAttacksNeeded}", Color.LightBlue);
            }
        }
        
        // 添加异界能量
        public void AddCrossSystemEnergy(float amount)
        {
            CrossSystemEnergy = Math.Min(CrossSystemEnergy + amount, MaxCrossSystemEnergy);
            
            // 能量满值时获得全能Buff
            if (CrossSystemEnergy >= MaxCrossSystemEnergy && !HasUniversalBuff)
            {
                HasUniversalBuff = true;
                UniversalBuffTimer = UniversalBuffDuration;
                Main.NewText("异界能量满溢！体系武器获得全能伤害能力！可攻击任何体系目标！持续10秒", Color.Purple);
            }
        }
        
        // 重置异界能量
        public void ResetCrossSystemEnergy()
        {
            CrossSystemEnergy = 0f;
            HasUniversalBuff = false;
            UniversalBuffTimer = 0;
        }
        
        // 更新全能Buff计时器
        public override void PostUpdate()
        {
            base.PostUpdate();
            
            if (HasUniversalBuff && UniversalBuffTimer > 0)
            {
                UniversalBuffTimer--;
                
                // Buff结束时重置
                if (UniversalBuffTimer <= 0)
                {
                    HasUniversalBuff = false;
                    CrossSystemEnergy = 0f;
                    
                    // 将当前手持武器的伤害类型改回原来的体系伤害类型
                    var item = Player.HeldItem;
                    if (item.ModItem != null && item.ModItem is ISystemItem systemItem)
                    {
                        // 根据武器体系设置对应的伤害类型
                        switch (systemItem.RequiredSystem)
                        {
                            case SystemType.Cultivation:
                                item.DamageType = ModContent.GetInstance<CultivationDamage>();
                                break;
                            case SystemType.Technology:
                                item.DamageType = ModContent.GetInstance<TechnologyDamage>();
                                break;
                            case SystemType.Martial:
                                item.DamageType = ModContent.GetInstance<MartialDamage>();
                                break;
                            case SystemType.Arcane:
                                item.DamageType = ModContent.GetInstance<ArcaneDamage>();
                                break;
                        }
                    }
                    
                    Main.NewText("全能状态结束，异界能量已重置", Color.Orange);
                }
            }
            
            // 检测ESC键，关闭UI
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape) && 
                !Main.oldKeyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape))
            {
                ShowResetConfirmUI = false;
                ShowSystemSelectUI = false;
                SystemInfoUI.ShowDeathStorageUI = false;
            }
            
            // 检测R键输入，触发重修UI
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.R) && 
                !Main.oldKeyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.R))
            {
                // 检查是否可以重修
                if (CanResetCareer())
                {
                    ShowResetConfirmUI = true;
                    ShowSystemSelectUI = false;
                }
            }
            
            // 检测O键输入，打开死亡空间界面
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.O) && 
                !Main.oldKeyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.O))
            {
                // 检查是否有死亡空间物品
                if (DeathStorageItems.Count > 0)
                {
                    SystemInfoUI.ShowDeathStorageUI = true;
                    SystemInfoUI.DeathStorageScrollOffset = 0;
                }
                else
                {
                    Main.NewText("死亡空间中没有物品", Color.Gray);
                }
            }
        }
        
        // 显示重修选项UI
        private void ShowResetCareerUI()
        {
            Main.NewText("=== 转世重修系统 ===", Color.Yellow);
            Main.NewText("⚠️ 警告：转世重修将清空所有物品！", Color.Red);
            Main.NewText("包括：装备、武器、饰品、金钱、弹药等", Color.Orange);
            Main.NewText("你的装备将被保存在死亡空间中", Color.Gray);
            Main.NewText("击败最终Boss后可获得死亡空间钥匙", Color.LightBlue);
            Main.NewText("", Color.White);
            Main.NewText("选择重修体系:", Color.Yellow);
            Main.NewText("1 - 修仙体系", Color.Green);
            Main.NewText("2 - 科技体系", Color.Blue);
            Main.NewText("3 - 武道体系", Color.Red);
            Main.NewText("4 - 奥术体系", Color.Purple);
            Main.NewText("", Color.White);
            Main.NewText("输入 /system reset <体系名> 确认转世", Color.White);
            Main.NewText("输入 /system cancel 取消转世", Color.Gray);
        }
        
        // 处理重修确认
        public void ConfirmReset()
        {
            ShowResetConfirmUI = false;
            ShowSystemSelectUI = true;
        }
        
        // 取消重修
        public void CancelReset()
        {
            ShowResetConfirmUI = false;
            ShowSystemSelectUI = false;
            Main.NewText("转世已取消", Color.Gray);
        }
        
        // 选择体系并转世
        public void SelectSystemAndReset(SystemType system)
        {
            ShowResetConfirmUI = false;
            ShowSystemSelectUI = false;
            ResetCareer(system);
        }
        
        // 转世重修方法
        public void ResetCareer(SystemType newSystem)
        {
            // 保存当前装备到死亡空间（累积保存，不清空）
            SaveItemsToDeathStorage();
            
            // 计算保留属性（只保留防御力）
            float retentionRate = 0.2f;
            float currentDefense = Player.statDefense;  // 当前防御（包含装备）
            
            RetainedHealth = 0f; // 不保留生命上限
            RetainedMana = 0f;   // 不保留魔法上限
            RetainedDefense = currentDefense * retentionRate;
            
            // 清空玩家所有物品
            ClearAllPlayerItems();
            
            // 给予初始装备
            GiveInitialItems();
            
            // 重置体系相关状态
            CurrentSystem = newSystem;
            CrossSystemEnergy = 0f;
            HasUniversalBuff = false;
            UniversalBuffTimer = 0;
            
            // 保持生命和魔法上限不变，只恢复满血满蓝
            Player.statLife = Player.statLifeMax2;
            Player.statMana = Player.statManaMax2;
            
            Main.NewText($"转世完成！新体系：{GetSystemName(newSystem)}", Color.Green);
            Main.NewText($"保留防御值：{RetainedDefense:F0}", Color.Yellow);
        }
        
        // 保存物品到死亡空间（累积保存）
        private void SaveItemsToDeathStorage()
        {
            // 不清空现有物品，而是添加新物品
            
            // 保存装备栏物品
            for (int i = 0; i < Player.armor.Length; i++)
            {
                if (!Player.armor[i].IsAir)
                {
                    DeathStorageItems.Add(Player.armor[i].Clone());
                }
            }
            
            // 保存时装栏物品
            for (int i = 0; i < Player.miscDyes.Length; i++)
            {
                if (!Player.miscDyes[i].IsAir)
                {
                    DeathStorageItems.Add(Player.miscDyes[i].Clone());
                }
            }
            
            // 保存饰品栏物品
            for (int i = 0; i < Player.miscEquips.Length; i++)
            {
                if (!Player.miscEquips[i].IsAir)
                {
                    DeathStorageItems.Add(Player.miscEquips[i].Clone());
                }
            }
            
            // 保存物品栏重要物品（前10个格子，使用Name过滤铜短剑）
            for (int i = 0; i < Math.Min(10, Player.inventory.Length); i++)
            {
                if (!Player.inventory[i].IsAir && Player.inventory[i].Name != "Copper Shortsword")
                {
                    DeathStorageItems.Add(Player.inventory[i].Clone());
                }
            }
        }
        
        // 清空玩家所有物品
        private void ClearAllPlayerItems()
        {
            // 清空装备栏
            for (int i = 0; i < Player.armor.Length; i++)
            {
                Player.armor[i] = new Item();
            }
            
            // 清空时装栏
            for (int i = 0; i < Player.miscDyes.Length; i++)
            {
                Player.miscDyes[i] = new Item();
            }
            
            // 清空饰品栏
            for (int i = 0; i < Player.miscEquips.Length; i++)
            {
                Player.miscEquips[i] = new Item();
            }
            
            // 清空物品栏
            for (int i = 0; i < Player.inventory.Length; i++)
            {
                Player.inventory[i] = new Item();
            }
            
            // 清空金钱
            Player.statLife = 0;
            Player.statMana = 0;
        }
        
        // 给予初始装备
        private void GiveInitialItems()
        {
            // 给予铜短剑
            Player.inventory[0] = new Item(ItemID.CopperShortsword);
            
            // 给予铜镐
            Player.inventory[1] = new Item(ItemID.CopperPickaxe);
            
            // 给予铜斧
            Player.inventory[2] = new Item(ItemID.CopperAxe);
            
            // 给予火把
            Player.inventory[3] = new Item(ItemID.Torch, 50);
        }
        
        // 在装备更新时处理保留的防御值
        public override void UpdateEquips()
        {
            base.UpdateEquips();
            
            // 应用保留的防御值
            if (RetainedDefense > 0)
            {
                Player.statDefense += (int)RetainedDefense;
            }
        }
        
        // 全能Buff处理 - 让体系武器获得全能伤害能力
        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            base.ModifyWeaponDamage(item, ref damage);
            
            // 如果是模组武器，处理全能Buff效果
            if (item.ModItem != null && item.ModItem is ISystemItem systemItem)
            {
                // 检查武器体系与玩家体系是否匹配
                bool isSystemMatch = systemItem.RequiredSystem == CurrentSystem;
                bool isUniversalDamage = item.DamageType == ModContent.GetInstance<UniversalDamage>();
                
                // 全能Buff效果：在全能状态下，体系武器变成全能伤害类型
                if (HasUniversalBuff && isSystemMatch && !isUniversalDamage)
                {
                    // 将武器伤害类型改为全能伤害
                    item.DamageType = ModContent.GetInstance<UniversalDamage>();
                    // 添加全能伤害加成
                    damage = damage.CombineWith(new StatModifier(0.2f, 0f, 0f, 0f)); // 20%全能伤害加成
                }
            }
        }
        
        // 处理全能伤害 - 让体系武器能够对所有体系造成伤害
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            
            // 获取当前使用的武器
            var item = Player.HeldItem;
            
            // 如果是模组武器且处于全能状态
            if (item.ModItem != null && item.ModItem is ISystemItem systemItem && HasUniversalBuff)
            {
                // 检查是否是体系武器
                if (systemItem.RequiredSystem == CurrentSystem)
                {
                    // 体系武器在全能状态下获得全能伤害加成
                    modifiers.FinalDamage *= 1.2f; // 20%全能伤害加成
                    
                    // 可选：添加视觉提示
                    if (Main.rand.NextBool(10)) // 10%概率显示提示
                    {
                        Main.NewText("全能伤害！", Color.Purple);
                    }
                }
            }
            
            // 异界能量获取逻辑：攻击不同体系的Boss
            if (target.ModNPC != null && target.ModNPC is ISystemBoss bossSystem)
            {
                // 检查Boss体系与玩家体系是否不同
                if (bossSystem.BossSystem != CurrentSystem && bossSystem.BossSystem != SystemType.None)
                {
                    // 攻击不同体系的Boss，增加异界能量
                    AddCrossSystemEnergyByAttack();
                }
            }
            // 原版Boss也视为不同体系（用于测试）
            else if (target.boss && target.ModNPC == null)
            {
                // 攻击原版Boss，增加异界能量
                AddCrossSystemEnergyByAttack();
            }
        }
        
        // 获取体系名称
        public static string GetSystemName(SystemType system)
        {
            return system switch
            {
                SystemType.Cultivation => "修仙",
                SystemType.Technology => "科技",
                SystemType.Martial => "武道",
                SystemType.Arcane => "奥术",
                _ => "未知"
            };
        }
        
        // 保存数据到存档
        public override void SaveData(TagCompound tag)
        {
            tag["CurrentSystem"] = (int)CurrentSystem;
            tag["CrossSystemEnergy"] = CrossSystemEnergy;
            tag["HasUniversalBuff"] = HasUniversalBuff;
            tag["UniversalBuffTimer"] = UniversalBuffTimer;
            tag["RetainedHealth"] = RetainedHealth;
            tag["RetainedMana"] = RetainedMana;
            tag["RetainedDefense"] = RetainedDefense;
            tag["HasDeathStorage"] = HasDeathStorage;
            tag["ShowResetConfirmUI"] = ShowResetConfirmUI;
            tag["ShowSystemSelectUI"] = ShowSystemSelectUI;
            tag["CrossSystemAttackCount"] = CrossSystemAttackCount;
            
            // 保存死亡空间物品
            var deathStorageData = new List<TagCompound>();
            foreach (var item in DeathStorageItems)
            {
                var itemData = new TagCompound();
                SaveItemData(item, itemData);
                deathStorageData.Add(itemData);
            }
            tag["DeathStorageItems"] = deathStorageData;
        }
        
        // 从存档加载数据
        public override void LoadData(TagCompound tag)
        {
            CurrentSystem = (SystemType)tag.GetInt("CurrentSystem");
            CrossSystemEnergy = tag.GetFloat("CrossSystemEnergy");
            HasUniversalBuff = tag.GetBool("HasUniversalBuff");
            UniversalBuffTimer = tag.GetInt("UniversalBuffTimer");
            RetainedHealth = tag.GetFloat("RetainedHealth");
            RetainedMana = tag.GetFloat("RetainedMana");
            RetainedDefense = tag.GetFloat("RetainedDefense");
            HasDeathStorage = tag.GetBool("HasDeathStorage");
            ShowResetConfirmUI = tag.GetBool("ShowResetConfirmUI");
            ShowSystemSelectUI = tag.GetBool("ShowSystemSelectUI");
            CrossSystemAttackCount = tag.GetInt("CrossSystemAttackCount");
            
            // 确保全能状态的一致性
            if (HasUniversalBuff && UniversalBuffTimer <= 0)
            {
                HasUniversalBuff = false;
                CrossSystemEnergy = 0f;
            }
            
            // 加载死亡空间物品
            DeathStorageItems.Clear();
            if (tag.ContainsKey("DeathStorageItems"))
            {
                var deathStorageData = tag.GetList<TagCompound>("DeathStorageItems");
                foreach (var itemData in deathStorageData)
                {
                    var item = LoadItemData(itemData);
                    DeathStorageItems.Add(item);
                }
            }
        }
        
        // 保存物品数据
        private void SaveItemData(Item item, TagCompound tag)
        {
            tag["type"] = item.type;
            tag["stack"] = item.stack;
            tag["prefix"] = item.prefix;
        }
        
        // 加载物品数据
        private Item LoadItemData(TagCompound tag)
        {
            var item = new Item();
            item.SetDefaults(tag.GetInt("type"));
            item.stack = tag.GetInt("stack");
            item.prefix = tag.GetInt("prefix");
            return item;
        }
    }
}

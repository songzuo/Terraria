using Terraria;
using Terraria.ModLoader;
using TerrariaMod.Systems;
using Microsoft.Xna.Framework;
using System;

namespace TerrariaMod.Systems
{
    public class SystemCommands : ModCommand
    {
        public override string Command => "system";
        public override string Description => "体系系统命令";
        public override CommandType Type => CommandType.Chat;

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (args.Length == 0)
            {
                Main.NewText("用法: /system <命令>", Color.White);
                Main.NewText("命令: reset <体系> | energy <数值> | attack <次数> | info | cancel | storage | claim <序号|all> | clear", Color.White);
                return;
            }

            var player = Main.LocalPlayer;
            var systemPlayer = player.GetModPlayer<SystemPlayer>();

            switch (args[0].ToLower())
            {
                case "reset":
                    if (args.Length < 2)
                    {
                        Main.NewText("用法: /system reset <体系>", Color.Red);
                        Main.NewText("体系: cultivation | technology | martial | arcane", Color.Yellow);
                        Main.NewText("⚠️ 警告：转世将清空所有物品！", Color.Red);
                        Main.NewText("或者按 R 键打开重修界面", Color.White);
                        return;
                    }
                    
                    SystemType newSystem = args[1].ToLower() switch
                    {
                        "cultivation" => SystemType.Cultivation,
                        "technology" => SystemType.Technology,
                        "martial" => SystemType.Martial,
                        "arcane" => SystemType.Arcane,
                        _ => SystemType.None
                    };
                    
                    if (newSystem == SystemType.None)
                    {
                        Main.NewText("无效的体系名称！", Color.Red);
                        return;
                    }
                    
                    systemPlayer.ResetCareer(newSystem);
                    break;

                case "confirm":
                    systemPlayer.ConfirmReset();
                    break;

                case "cancel":
                    systemPlayer.CancelReset();
                    break;

                case "energy":
                    if (args.Length < 2 || !float.TryParse(args[1], out float energy))
                    {
                        Main.NewText("用法: /system energy <数值>", Color.Red);
                        return;
                    }
                    
                    systemPlayer.AddCrossSystemEnergy(energy);
                    Main.NewText($"添加了 {energy} 点异界能量", Color.Green);
                    break;

                case "attack":
                    if (args.Length < 2 || !int.TryParse(args[1], out int attackCount))
                    {
                        Main.NewText("用法: /system attack <次数>", Color.Red);
                        return;
                    }
                    
                    for (int i = 0; i < attackCount; i++)
                    {
                        systemPlayer.AddCrossSystemEnergyByAttack();
                    }
                    Main.NewText($"模拟了 {attackCount} 次攻击，当前进度: {systemPlayer.CrossSystemAttackCount}/{SystemPlayer.CrossSystemAttacksNeeded}", Color.Green);
                    break;

                case "storage":
                    if (systemPlayer.DeathStorageItems.Count > 0)
                    {
                        Main.NewText($"死亡空间中有 {systemPlayer.DeathStorageItems.Count} 件物品", Color.LightBlue);
                        for (int i = 0; i < Math.Min(5, systemPlayer.DeathStorageItems.Count); i++)
                        {
                            var item = systemPlayer.DeathStorageItems[i];
                            Main.NewText($"  {i + 1}. {item.Name} x{item.stack}", Color.Gray);
                        }
                        if (systemPlayer.DeathStorageItems.Count > 5)
                        {
                            Main.NewText($"  ... 还有 {systemPlayer.DeathStorageItems.Count - 5} 件物品", Color.Gray);
                        }
                    }
                    else
                    {
                        Main.NewText("死亡空间为空", Color.Gray);
                    }
                    break;

                case "claim":
                    if (systemPlayer.DeathStorageItems.Count == 0)
                    {
                        Main.NewText("死亡空间为空", Color.Gray);
                        return;
                    }
                    
                    if (args.Length < 2)
                    {
                        Main.NewText("用法: /system claim <序号|all>", Color.Red);
                        Main.NewText("示例: /system claim 1 或 /system claim all", Color.Yellow);
                        return;
                    }
                    
                    if (args[1].ToLower() == "all")
                    {
                        // 取回所有物品
                        int claimedCount = 0;
                        for (int i = systemPlayer.DeathStorageItems.Count - 1; i >= 0; i--)
                        {
                            if (TryGiveItemToPlayer(player, systemPlayer.DeathStorageItems[i]))
                            {
                                systemPlayer.DeathStorageItems.RemoveAt(i);
                                claimedCount++;
                            }
                        }
                        Main.NewText($"成功取回 {claimedCount} 件物品", Color.Green);
                    }
                    else if (int.TryParse(args[1], out int index))
                    {
                        // 取回指定物品
                        index--; // 转换为0基索引
                        if (index >= 0 && index < systemPlayer.DeathStorageItems.Count)
                        {
                            var item = systemPlayer.DeathStorageItems[index];
                            if (TryGiveItemToPlayer(player, item))
                            {
                                systemPlayer.DeathStorageItems.RemoveAt(index);
                                Main.NewText($"成功取回 {item.Name} x{item.stack}", Color.Green);
                            }
                        }
                        else
                        {
                            Main.NewText($"无效的序号！范围: 1-{systemPlayer.DeathStorageItems.Count}", Color.Red);
                        }
                    }
                    else
                    {
                        Main.NewText("无效的参数！使用数字序号或 'all'", Color.Red);
                    }
                    break;

                case "clear":
                    if (systemPlayer.DeathStorageItems.Count > 0)
                    {
                        int clearedCount = systemPlayer.DeathStorageItems.Count;
                        systemPlayer.DeathStorageItems.Clear();
                        Main.NewText($"已清空死亡空间，删除了 {clearedCount} 件物品", Color.Red);
                    }
                    else
                    {
                        Main.NewText("死亡空间已经为空", Color.Gray);
                    }
                    break;

                case "info":
                    Main.NewText($"当前体系: {SystemPlayer.GetSystemName(systemPlayer.CurrentSystem)}", Color.White);
                    Main.NewText($"异界能量: {systemPlayer.CrossSystemEnergy:F0}/{SystemPlayer.MaxCrossSystemEnergy}", Color.Orange);
                    Main.NewText($"全能状态: {(systemPlayer.HasUniversalBuff ? "是" : "否")}", Color.Purple);
                    Main.NewText($"保留生命: {systemPlayer.RetainedHealth:F0}", Color.Yellow);
                    Main.NewText($"保留魔法: {systemPlayer.RetainedMana:F0}", Color.Yellow);
                    Main.NewText($"保留防御: {systemPlayer.RetainedDefense:F0}", Color.Yellow);
                    Main.NewText($"死亡空间物品: {systemPlayer.DeathStorageItems.Count} 件", Color.LightBlue);
                    break;

                default:
                    Main.NewText("未知命令！", Color.Red);
                    break;
            }
        }

        // 尝试将物品给予玩家
        private bool TryGiveItemToPlayer(Player player, Item item)
        {
            // 尝试找到物品栏空位
            for (int i = 0; i < player.inventory.Length; i++)
            {
                if (player.inventory[i].IsAir)
                {
                    player.inventory[i] = item.Clone();
                    return true;
                }
            }
            
            // 如果物品栏满了，尝试堆叠
            for (int i = 0; i < player.inventory.Length; i++)
            {
                if (player.inventory[i].type == item.type && 
                    player.inventory[i].stack < player.inventory[i].maxStack)
                {
                    int spaceLeft = player.inventory[i].maxStack - player.inventory[i].stack;
                    int toAdd = Math.Min(spaceLeft, item.stack);
                    player.inventory[i].stack += toAdd;
                    
                    if (toAdd >= item.stack)
                    {
                        return true; // 完全添加
                    }
                    else
                    {
                        item.stack -= toAdd; // 继续寻找空间
                    }
                }
            }
            
            Main.NewText("物品栏已满，无法取回物品", Color.Red);
            return false;
        }
    }
}

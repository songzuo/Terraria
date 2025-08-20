using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.Systems;
using TerrariaMod.DamageTypes;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace TerrariaMod.Items
{
    public class ArcaneHelmet : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = 1000;
            Item.rare = ItemRarityID.Purple;
            Item.defense = 0; // 基础防御设为0，避免重复计算
            Item.headSlot = 0; // 头盔槽位
        }

        public override void UpdateEquip(Player player)
        {
            // 奥术体系装备效果 - 对所有体系都有效
            player.statDefense += 3; // 额外防御
            player.statManaMax2 += 20; // 魔法上限
            player.GetDamage(ModContent.GetInstance<ArcaneDamage>()) += 0.1f; // 奥术伤害加成
        }
        
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // 添加装备效果信息
            tooltips.Add(new TooltipLine(Mod, "ArcaneEffect", "奥术体系装备效果："));
            tooltips.Add(new TooltipLine(Mod, "ArcaneDefense", "  +3 防御力"));
            tooltips.Add(new TooltipLine(Mod, "ArcaneMana", "  +20 魔法上限"));
            tooltips.Add(new TooltipLine(Mod, "ArcaneDamage", "  +10% 奥术伤害"));
        }

        public override void AddRecipes()
        {
            // 测试配方 - 使用任何物品制作
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 1)
                .Register();
        }
    }
}

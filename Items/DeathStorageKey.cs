using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using TerrariaMod.Systems;
using TerrariaMod.UI;
using System;

namespace TerrariaMod.Items
{
    public class DeathStorageKey : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.value = 0;
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item4;
            Item.autoReuse = false;
            Item.consumable = false;
        }

        public override bool CanUseItem(Player player)
        {
            var systemPlayer = player.GetModPlayer<SystemPlayer>();
            return systemPlayer.DeathStorageItems.Count > 0;
        }

        public override bool? UseItem(Player player)
        {
            var systemPlayer = player.GetModPlayer<SystemPlayer>();
            
            if (systemPlayer.DeathStorageItems.Count > 0)
            {
                // 打开死亡空间界面
                SystemInfoUI.ShowDeathStorageUI = true;
                SystemInfoUI.DeathStorageScrollOffset = 0;
                Main.NewText("打开了死亡空间...", Color.Purple);
            }
            else
            {
                Main.NewText("死亡空间中没有物品", Color.Gray);
            }
            
            return true;
        }

        public override void AddRecipes()
        {
            // 开发者配方 - 使用任何物品制作
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 1)
                .Register();
        }
    }
}

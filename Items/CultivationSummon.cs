using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.NPCs;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace TerrariaMod.Items
{
    public class CultivationSummon : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(0, 5, 0, 0);
        }
        
        public override void SetStaticDefaults()
        {
            // 使用本地化文件定义名称和描述，移除老版本API调用
        }
        
        public override bool? UseItem(Player player)
        {
            // 检查是否已经有修仙Boss存在
            if (NPC.AnyNPCs(ModContent.NPCType<CultivationBoss>()))
            {
                Main.NewText("修仙老祖已经存在！", Color.Red);
                return false;
            }
            
            // 检查是否在服务器端
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                Main.NewText("请在单人模式下使用此召唤物", Color.Yellow);
                return false;
            }
            
            // 召唤修仙Boss
            int bossType = ModContent.NPCType<CultivationBoss>();
            int bossIndex = NPC.NewNPC(NPC.GetSource_NaturalSpawn(), (int)player.Center.X, (int)player.Center.Y - 100, bossType);
            
            if (bossIndex >= 0)
            {
                Main.NewText("修仙老祖降临！", Color.Green);
                
                // 如果是多人模式，同步到其他玩家
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, bossIndex);
                }
                
                return true;
            }
            else
            {
                Main.NewText("召唤失败！", Color.Red);
                return false;
            }
        }
        
        public override void AddRecipes()
        {
            // 测试配方
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 1)
                .Register();
        }
    }
}

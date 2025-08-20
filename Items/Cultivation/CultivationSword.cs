using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.DamageTypes;
using TerrariaMod.Systems;

namespace TerrariaMod.Items.Cultivation
{
    public class CultivationSword : ModItem, ISystemItem
    {
        public SystemType RequiredSystem => SystemType.Cultivation;
        
        public override string Texture => "TerrariaMod/Items/Cultivation/CultivationSword";
        
        public override void SetDefaults()
        {
            Item.damage = 25;
            Item.DamageType = ModContent.GetInstance<CultivationDamage>();
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 10);
            recipe.AddIngredient(ItemID.StoneBlock, 20);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.DamageTypes;
using TerrariaMod.Systems;

namespace TerrariaMod.Items.Martial
{
    public class MartialFist : ModItem, ISystemItem
    {
        public SystemType RequiredSystem => SystemType.Martial;
        
        public override string Texture => "TerrariaMod/Items/Martial/MartialFist";
        
        public override void SetDefaults()
        {
            Item.damage = 35;
            Item.DamageType = ModContent.GetInstance<MartialDamage>();
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Leather, 10);
            recipe.AddIngredient(ItemID.IronBar, 5);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}


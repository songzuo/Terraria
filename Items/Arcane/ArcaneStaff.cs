using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.DamageTypes;
using TerrariaMod.Systems;

namespace TerrariaMod.Items.Arcane
{
    public class ArcaneStaff : ModItem, ISystemItem
    {
        public SystemType RequiredSystem => SystemType.Arcane;
        
        public override string Texture => "TerrariaMod/Items/Arcane/ArcaneStaff";
        
        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = ModContent.GetInstance<ArcaneDamage>();
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item8;
            Item.autoReuse = true;
            Item.mana = 10;
            Item.shoot = ProjectileID.MagicMissile;
            Item.shootSpeed = 8f;
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Wood, 15);
            recipe.AddIngredient(ItemID.Sapphire, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

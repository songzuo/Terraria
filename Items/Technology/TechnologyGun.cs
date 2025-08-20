using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.DamageTypes;
using TerrariaMod.Systems;

namespace TerrariaMod.Items.Technology
{
    public class TechnologyGun : ModItem, ISystemItem
    {
        public SystemType RequiredSystem => SystemType.Technology;
        
        public override string Texture => "TerrariaMod/Items/Technology/TechnologyGun";
        
        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = ModContent.GetInstance<TechnologyDamage>();
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 12f;
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.IronBar, 10);
            recipe.AddIngredient(ItemID.Wood, 5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}


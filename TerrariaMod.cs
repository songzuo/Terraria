using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;
using TerrariaMod.DamageTypes;

namespace TerrariaMod
{
    public class TerrariaMod : Mod
    {
        public override void Load()
        {
            // 模组加载时的代码
            Main.NewText("TerrariaMod已加载！", Color.Green);
        }

        public override void Unload()
        {
            // 模组卸载时的代码
        }
    }
}

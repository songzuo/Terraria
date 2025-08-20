using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using TerrariaMod.UI;
using Microsoft.Xna.Framework;

namespace TerrariaMod.Systems
{
    public class SystemSelectionTrigger : ModSystem
    {
        public static bool hasShownSelectionUI = false;
        
        public override void OnWorldLoad()
        {
            // 世界加载时重置标志
            hasShownSelectionUI = false;
        }
        
        public override void PostUpdateEverything()
        {
            // 检查玩家是否已选择体系
            if (Main.LocalPlayer.active && !hasShownSelectionUI)
            {
                var systemPlayer = Main.LocalPlayer.GetModPlayer<SystemPlayer>();
                if (systemPlayer.CurrentSystem == SystemType.None)
                {
                    // 弹出体系选择UI
                    if (UserInterface.ActiveInstance == null)
                    {
                        UserInterface.ActiveInstance = new UserInterface();
                    }
                    UserInterface.ActiveInstance.SetState(new SystemSelectionUI());
                    hasShownSelectionUI = true;
                    
                    // 输出调试信息
                    Main.NewText("触发体系选择UI", Color.Yellow);
                }
            }
        }
        
        public override void Unload()
        {
            hasShownSelectionUI = false;
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using TerrariaMod.Systems;

namespace TerrariaMod.UI
{
    public class SystemSelectionUI : UIState
    {
        private UIPanel mainPanel;
        
        public override void OnInitialize()
        {
            // 创建主面板
            mainPanel = new UIPanel();
            mainPanel.Width.Set(400, 0);
            mainPanel.Height.Set(300, 0);
            mainPanel.HAlign = 0.5f;
            mainPanel.VAlign = 0.5f;
            mainPanel.BackgroundColor = new Color(0, 0, 0, 200);
            Append(mainPanel);
            
            // 创建标题
            UIText title = new UIText("选择你的体系");
            title.HAlign = 0.5f;
            title.Top.Set(20, 0);
            title.TextColor = Color.White;
            mainPanel.Append(title);
            
            // 创建体系选择按钮
            CreateSystemButton(SystemType.Cultivation, "修仙体系", 60, Color.Green);
            CreateSystemButton(SystemType.Technology, "科技体系", 100, Color.Blue);
            CreateSystemButton(SystemType.Martial, "武道体系", 140, Color.Red);
            CreateSystemButton(SystemType.Arcane, "奥术体系", 180, Color.Purple);
        }
        
        private void CreateSystemButton(SystemType system, string name, float top, Color color)
        {
            UITextPanel<string> button = new UITextPanel<string>(name);
            button.Width.Set(200, 0);
            button.Height.Set(30, 0);
            button.HAlign = 0.5f;
            button.Top.Set(top, 0);
            button.OnLeftClick += (evt, element) => SelectSystem(system);
            button.BackgroundColor = color;
            button.BorderColor = Color.White;
            mainPanel.Append(button);
        }
        
        private void SelectSystem(SystemType system)
        {
            var player = Main.LocalPlayer;
            var systemPlayer = player.GetModPlayer<SystemPlayer>();
            systemPlayer.CurrentSystem = system;
            
            Main.NewText($"你选择了{SystemPlayer.GetSystemName(system)}！", Color.Green);
            
            // 关闭UI
            UserInterface.ActiveInstance.SetState(null);
        }
    }
}

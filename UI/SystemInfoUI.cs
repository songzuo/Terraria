using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using TerrariaMod.Systems;
using System;
using System.Text;

namespace TerrariaMod.UI
{
    public class SystemInfoUI : ModSystem
    {
        // 死亡空间界面状态
        public static bool ShowDeathStorageUI = false;
        public static int DeathStorageScrollOffset = 0;
        public const int ItemsPerPage = 20; // 每页显示20个物品
        
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            var player = Main.LocalPlayer;
            var systemPlayer = player.GetModPlayer<SystemPlayer>();
            
            // 显示重修确认界面
            if (systemPlayer.ShowResetConfirmUI)
            {
                DrawResetConfirmUI(spriteBatch);
            }
            
            // 显示体系选择界面
            if (systemPlayer.ShowSystemSelectUI)
            {
                DrawSystemSelectUI(spriteBatch);
            }
            
            // 显示死亡空间界面
            if (ShowDeathStorageUI)
            {
                DrawDeathStorageUI(spriteBatch, systemPlayer);
            }
            
            if (systemPlayer.CurrentSystem != SystemType.None)
            {
                // 显示当前体系
                string systemText = $"当前体系: {SystemPlayer.GetSystemName(systemPlayer.CurrentSystem)}";
                Vector2 textPos = new Vector2(10, 50);
                Utils.DrawBorderString(spriteBatch, systemText, textPos, Color.White);
                
                // 显示异界能量
                string energyText = $"异界能量: {systemPlayer.CrossSystemEnergy:F0}/{SystemPlayer.MaxCrossSystemEnergy}";
                Vector2 energyPos = new Vector2(10, 70);
                Color energyColor = systemPlayer.HasUniversalBuff ? Color.Purple : Color.Orange;
                Utils.DrawBorderString(spriteBatch, energyText, energyPos, energyColor);
                
                // 如果处于全能状态，显示提示和剩余时间
                if (systemPlayer.HasUniversalBuff)
                {
                    string buffText = $"[全能状态] 剩余时间: {systemPlayer.UniversalBuffTimer / 60f:F1}秒";
                    Vector2 buffPos = new Vector2(10, 90);
                    Utils.DrawBorderString(spriteBatch, buffText, buffPos, Color.Purple);
                }
                
                // 显示转世按钮提示
                string buttonText = systemPlayer.CanResetCareer() ? "按 R 键转世重修" : "穿戴模组装备后解锁重修";
                Vector2 buttonPos = new Vector2(10, 120);
                Color buttonColor = systemPlayer.CanResetCareer() ? Color.Yellow : Color.Gray;
                Utils.DrawBorderString(spriteBatch, buttonText, buttonPos, buttonColor);
                
                // 显示死亡空间提示（如果有物品）
                if (systemPlayer.DeathStorageItems.Count > 0)
                {
                    string openText = "按 O 键查看死亡空间";
                    Vector2 openPos = new Vector2(10, 140);
                    Utils.DrawBorderString(spriteBatch, openText, openPos, Color.Yellow);
                }
            }
        }
        
        // 绘制重修确认界面
        private void DrawResetConfirmUI(SpriteBatch spriteBatch)
        {
            // 半透明背景
            var screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
            var backgroundRect = new Rectangle(0, 0, (int)screenSize.X, (int)screenSize.Y);
            var backgroundTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            backgroundTexture.SetData(new[] { Color.Black });
            
            spriteBatch.Draw(backgroundTexture, backgroundRect, Color.Black * 0.7f);
            
            // 标题
            string title = "=== 转世重修确认 ===";
            Vector2 titlePos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 - 120);
            Utils.DrawBorderString(spriteBatch, title, titlePos, Color.Yellow, 1.5f);
            
            // 警告文字
            string warning = "⚠️ 警告：转世重修将清空所有物品！";
            Vector2 warningPos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 - 70);
            Utils.DrawBorderString(spriteBatch, warning, warningPos, Color.Red, 1.2f);
            
            string detail = "包括：装备、武器、饰品、金钱、弹药等";
            Vector2 detailPos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 - 40);
            Utils.DrawBorderString(spriteBatch, detail, detailPos, Color.Orange);
            
            string storage = "这些东西会消失很久，真的很久...";
            Vector2 storagePos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 - 10);
            Utils.DrawBorderString(spriteBatch, storage, storagePos, Color.Gray);
            
            string hope = "但也许有一天，你还能再见到它们";
            Vector2 hopePos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 + 20);
            Utils.DrawBorderString(spriteBatch, hope, hopePos, Color.LightBlue);
            
            // 按钮区域 - 调整位置避免重叠
            DrawButton(spriteBatch, "是", new Vector2(screenSize.X / 2 - 100, screenSize.Y / 2 + 60), Color.Green, "confirm");
            DrawButton(spriteBatch, "否", new Vector2(screenSize.X / 2 + 100, screenSize.Y / 2 + 60), Color.Red, "cancel");
            
            string escText = "按 ESC 键关闭界面";
            Vector2 escPos = new Vector2(screenSize.X / 2 - 20, screenSize.Y / 2 + 120);
            Utils.DrawBorderString(spriteBatch, escText, escPos, Color.Gray);
        }
        
        // 绘制体系选择界面
        private void DrawSystemSelectUI(SpriteBatch spriteBatch)
        {
            // 半透明背景
            var screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
            var backgroundRect = new Rectangle(0, 0, (int)screenSize.X, (int)screenSize.Y);
            var backgroundTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            backgroundTexture.SetData(new[] { Color.Black });
            
            spriteBatch.Draw(backgroundTexture, backgroundRect, Color.Black * 0.7f);
            
            // 标题
            string title = "=== 选择重修体系 ===";
            Vector2 titlePos = new Vector2(screenSize.X / 2, screenSize.Y / 2 - 120);
            Utils.DrawBorderString(spriteBatch, title, titlePos, Color.Yellow, 1.5f);
            
            // 体系按钮 - 调整位置避免与确认界面的"是"按钮重叠
            DrawButton(spriteBatch, "修仙体系", new Vector2(screenSize.X / 2 - 150, screenSize.Y / 2 - 60), Color.Green, "cultivation");
            DrawButton(spriteBatch, "科技体系", new Vector2(screenSize.X / 2 + 150, screenSize.Y / 2 - 60), Color.Blue, "technology");
            DrawButton(spriteBatch, "武道体系", new Vector2(screenSize.X / 2 - 150, screenSize.Y / 2 + 20), Color.Red, "martial"); // 向上移动
            DrawButton(spriteBatch, "奥术体系", new Vector2(screenSize.X / 2 + 150, screenSize.Y / 2 + 20), Color.Purple, "arcane"); // 向上移动
            
            string escText = "按 ESC 键取消";
            Vector2 escPos = new Vector2(screenSize.X / 2, screenSize.Y / 2 + 80); // 向下移动
            Utils.DrawBorderString(spriteBatch, escText, escPos, Color.Gray);
        }
        
        // 绘制按钮
        private void DrawButton(SpriteBatch spriteBatch, string text, Vector2 position, Color color, string action)
        {
            var systemPlayer = Main.LocalPlayer.GetModPlayer<SystemPlayer>();
            
            // 按钮背景
            var buttonRect = new Rectangle((int)position.X - 60, (int)position.Y - 15, 120, 30);
            var buttonTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            buttonTexture.SetData(new[] { Color.White });
            
            // 检查鼠标悬停
            var mousePos = Main.MouseScreen;
            bool isHovered = buttonRect.Contains((int)mousePos.X, (int)mousePos.Y);
            
            // 绘制按钮背景
            Color backgroundColor = isHovered ? Color.LightGray : Color.Gray;
            spriteBatch.Draw(buttonTexture, buttonRect, backgroundColor * 0.8f);
            
            // 绘制按钮边框
            var borderRect = new Rectangle(buttonRect.X - 1, buttonRect.Y - 1, buttonRect.Width + 2, buttonRect.Height + 2);
            spriteBatch.Draw(buttonTexture, borderRect, color);
            
            // 绘制按钮文字
            Vector2 textPos = new Vector2(position.X, position.Y);
            Utils.DrawBorderString(spriteBatch, text, textPos, color, 1.0f);
            
            // 处理点击事件
            if (isHovered && Main.mouseLeft && Main.mouseLeftRelease)
            {
                HandleButtonClick(action);
            }
        }
        
        // 处理按钮点击
        private void HandleButtonClick(string action)
        {
            var systemPlayer = Main.LocalPlayer.GetModPlayer<SystemPlayer>();
            
            switch (action)
            {
                case "confirm":
                    systemPlayer.ConfirmReset();
                    break;
                case "cancel":
                    systemPlayer.CancelReset();
                    break;
                case "cultivation":
                    systemPlayer.SelectSystemAndReset(SystemType.Cultivation);
                    break;
                case "technology":
                    systemPlayer.SelectSystemAndReset(SystemType.Technology);
                    break;
                case "martial":
                    systemPlayer.SelectSystemAndReset(SystemType.Martial);
                    break;
                case "arcane":
                    systemPlayer.SelectSystemAndReset(SystemType.Arcane);
                    break;
            }
        }
        
        // 绘制死亡空间界面
        private void DrawDeathStorageUI(SpriteBatch spriteBatch, SystemPlayer systemPlayer)
        {
            var screenSize = new Vector2(Main.screenWidth, Main.screenHeight);
            
            // 半透明背景
            var backgroundRect = new Rectangle(0, 0, (int)screenSize.X, (int)screenSize.Y);
            var backgroundTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            backgroundTexture.SetData(new[] { Color.Black });
            spriteBatch.Draw(backgroundTexture, backgroundRect, Color.Black * 0.8f);
            
            // 主界面背景
            int panelWidth = 600;
            int panelHeight = 500;
            int panelX = (int)(screenSize.X / 2 - panelWidth / 2);
            int panelY = (int)(screenSize.Y / 2 - panelHeight / 2);
            
            var panelRect = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(backgroundTexture, panelRect, Color.DarkGray * 0.9f);
            
            // 标题
            string title = "=== 死亡空间 - 回忆之地 ===";
            Vector2 titlePos = new Vector2(screenSize.X / 2, panelY + 30);
            Utils.DrawBorderString(spriteBatch, title, titlePos, Color.Purple, 1.5f);
            
            // 物品数量信息
            string countText = $"共保存了 {systemPlayer.DeathStorageItems.Count} 件物品";
            Vector2 countPos = new Vector2(screenSize.X / 2, panelY + 60);
            Utils.DrawBorderString(spriteBatch, countText, countPos, Color.LightBlue);
            
            // 绘制物品网格
            DrawItemGrid(spriteBatch, systemPlayer, panelX + 20, panelY + 100, panelWidth - 40, panelHeight - 150);
            
            // 操作提示
            string instructionText = "点击物品取回 | 按 ESC 关闭";
            Vector2 instructionPos = new Vector2(screenSize.X / 2, panelY + panelHeight - 30);
            Utils.DrawBorderString(spriteBatch, instructionText, instructionPos, Color.Gray);
        }
        
        // 绘制物品网格
        private void DrawItemGrid(SpriteBatch spriteBatch, SystemPlayer systemPlayer, int startX, int startY, int width, int height)
        {
            int itemsPerRow = 10;
            int itemSize = 40;
            int spacing = 5;
            
            int startIndex = DeathStorageScrollOffset * itemsPerRow;
            int endIndex = Math.Min(startIndex + ItemsPerPage, systemPlayer.DeathStorageItems.Count);
            
            for (int i = startIndex; i < endIndex; i++)
            {
                int row = (i - startIndex) / itemsPerRow;
                int col = (i - startIndex) % itemsPerRow;
                
                int x = startX + col * (itemSize + spacing);
                int y = startY + row * (itemSize + spacing);
                
                var item = systemPlayer.DeathStorageItems[i];
                var itemRect = new Rectangle(x, y, itemSize, itemSize);
                
                // 绘制物品背景
                var backgroundTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
                backgroundTexture.SetData(new[] { Color.White });
                spriteBatch.Draw(backgroundTexture, itemRect, Color.Gray * 0.5f);
                
                // 绘制物品图标
                if (item.type > 0)
                {
                    var itemTexture = TextureAssets.Item[item.type].Value;
                    spriteBatch.Draw(itemTexture, itemRect, Color.White);
                    
                    // 绘制数量
                    if (item.stack > 1)
                    {
                        string stackText = item.stack.ToString();
                        Vector2 stackPos = new Vector2(x + itemSize - 10, y + itemSize - 15);
                        Utils.DrawBorderString(spriteBatch, stackText, stackPos, Color.White, 0.8f);
                    }
                }
                
                // 检查鼠标悬停和点击
                var mousePos = Main.MouseScreen;
                if (itemRect.Contains((int)mousePos.X, (int)mousePos.Y))
                {
                    // 悬停效果
                    spriteBatch.Draw(backgroundTexture, itemRect, Color.Yellow * 0.3f);
                    
                    // 显示物品信息
                    string itemInfo = $"{item.Name} (序号: {i + 1})";
                    Vector2 infoPos = new Vector2(mousePos.X + 10, mousePos.Y - 20);
                    Utils.DrawBorderString(spriteBatch, itemInfo, infoPos, Color.White);
                    
                    // 点击取回
                    if (Main.mouseLeft && Main.mouseLeftRelease)
                    {
                        TryClaimItem(systemPlayer, i);
                    }
                }
            }
            
            // 绘制滚动按钮
            if (systemPlayer.DeathStorageItems.Count > ItemsPerPage)
            {
                DrawScrollButtons(spriteBatch, startX, startY, width, height, systemPlayer);
            }
        }
        
        // 绘制滚动按钮
        private void DrawScrollButtons(SpriteBatch spriteBatch, int startX, int startY, int width, int height, SystemPlayer systemPlayer)
        {
            var buttonTexture = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            buttonTexture.SetData(new[] { Color.White });
            
            // 上一页按钮
            var prevButtonRect = new Rectangle(startX + width - 80, startY + height - 40, 30, 20);
            Color prevColor = DeathStorageScrollOffset > 0 ? Color.Gray : Color.DarkGray;
            spriteBatch.Draw(buttonTexture, prevButtonRect, prevColor);
            Utils.DrawBorderString(spriteBatch, "←", new Vector2(prevButtonRect.X + 15, prevButtonRect.Y + 5), Color.White);
            
            // 下一页按钮
            var nextButtonRect = new Rectangle(startX + width - 40, startY + height - 40, 30, 20);
            int maxPages = (systemPlayer.DeathStorageItems.Count + ItemsPerPage - 1) / ItemsPerPage;
            Color nextColor = DeathStorageScrollOffset < maxPages - 1 ? Color.Gray : Color.DarkGray;
            spriteBatch.Draw(buttonTexture, nextButtonRect, nextColor);
            Utils.DrawBorderString(spriteBatch, "→", new Vector2(nextButtonRect.X + 15, nextButtonRect.Y + 5), Color.White);
            
            // 页码信息
            string pageText = $"{DeathStorageScrollOffset + 1}/{maxPages}";
            Vector2 pagePos = new Vector2(startX + width - 120, startY + height - 35);
            Utils.DrawBorderString(spriteBatch, pageText, pagePos, Color.White);
            
            // 处理滚动按钮点击
            var mousePos = Main.MouseScreen;
            if (Main.mouseLeft && Main.mouseLeftRelease)
            {
                if (prevButtonRect.Contains((int)mousePos.X, (int)mousePos.Y) && DeathStorageScrollOffset > 0)
                {
                    DeathStorageScrollOffset--;
                }
                else if (nextButtonRect.Contains((int)mousePos.X, (int)mousePos.Y) && DeathStorageScrollOffset < maxPages - 1)
                {
                    DeathStorageScrollOffset++;
                }
            }
        }
        
        // 尝试取回物品
        private void TryClaimItem(SystemPlayer systemPlayer, int index)
        {
            if (index >= 0 && index < systemPlayer.DeathStorageItems.Count)
            {
                var item = systemPlayer.DeathStorageItems[index];
                
                // 尝试给予物品给玩家
                if (TryGiveItemToPlayer(Main.LocalPlayer, item))
                {
                    // 从死亡空间移除
                    systemPlayer.DeathStorageItems.RemoveAt(index);
                    Main.NewText($"成功取回 {item.Name}", Color.Green);
                }
                else
                {
                    Main.NewText("物品栏已满，无法取回物品", Color.Red);
                }
            }
        }
        
        // 给予物品给玩家的辅助方法
        private bool TryGiveItemToPlayer(Player player, Item item)
        {
            // 查找空位或可堆叠的位置
            for (int i = 0; i < player.inventory.Length; i++)
            {
                if (player.inventory[i].IsAir)
                {
                    player.inventory[i] = item.Clone();
                    return true;
                }
                else if (player.inventory[i].type == item.type && 
                         player.inventory[i].stack < player.inventory[i].maxStack)
                {
                    int spaceLeft = player.inventory[i].maxStack - player.inventory[i].stack;
                    int toAdd = Math.Min(spaceLeft, item.stack);
                    player.inventory[i].stack += toAdd;
                    return true;
                }
            }
            return false;
        }
    }
}

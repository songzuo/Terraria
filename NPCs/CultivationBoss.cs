using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaMod.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;

namespace TerrariaMod.NPCs
{
    public class CultivationBoss : ModNPC, ISystemBoss
    {
        public SystemType BossSystem => SystemType.Cultivation;
        
        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 80;
            NPC.damage = 50;
            NPC.defense = 20;
            NPC.lifeMax = 2000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 10000f;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            
            // Boss必要设置
            NPC.BossBar = ModContent.GetInstance<CultivationBossBossBar>();
            NPC.netAlways = true;
            NPC.npcSlots = 10f;
            
            // 设置Boss音乐
            Music = MusicID.Boss1;
        }
        
        public override void SetStaticDefaults()
        {
            // 使用本地化文件定义名称，移除老版本API调用
        }
        
        public override void AI()
        {
            // 简单的Boss AI
            NPC.TargetClosest();
            Player player = Main.player[NPC.target];
            
            if (player.active && !player.dead)
            {
                // 向玩家移动
                Vector2 direction = player.Center - NPC.Center;
                direction.Normalize();
                NPC.velocity = direction * 3f;
                
                // 发射法术弹幕
                if (Main.rand.NextBool(60)) // 每60帧发射一次
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, direction * 8f, 
                        ProjectileID.MagicMissile, 30, 5f, Main.myPlayer);
                }
            }
        }
        
        public override void OnKill()
        {
            // Boss死亡时的效果
            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenTorch);
            }
            
            // 掉落修仙资源（这里先掉落一些测试物品）
            Item.NewItem(NPC.GetSource_Death(), NPC.position, NPC.width, NPC.height, ItemID.GoldCoin, Main.rand.Next(10, 20));
        }
        
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // 这里可以设置更复杂的掉落表
            // 暂时掉落一些测试物品
        }
    }
    
    // Boss血条类 - 使用MinionBossBossBar的API方式
    public class CultivationBossBossBar : ModBossBar
    {
        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            // 使用默认的Boss头图标
            return TextureAssets.NpcHead[36]; // 使用一个默认的头图标
        }
        
        public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)
        {
            // 检查NPC是否活跃
            NPC npc = Main.npc[info.npcIndexToAimAt];
            if (!npc.active)
                return false;

            // 设置生命值
            life = npc.life;
            lifeMax = npc.lifeMax;
            
            // 没有护盾
            shield = 0f;
            shieldMax = 0f;

            return true;
        }
    }
}

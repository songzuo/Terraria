using TerrariaMod.Systems;

namespace TerrariaMod.Systems
{
    // 用于标识模组物品的体系
    public interface ISystemItem
    {
        SystemType RequiredSystem { get; }
    }
    
    // 用于标识模组Boss的体系
    public interface ISystemBoss
    {
        SystemType BossSystem { get; }
    }
}

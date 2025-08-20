namespace TerrariaMod.Systems
{
    // 体系枚举
    public enum SystemType
    {
        None = 0,
        Cultivation = 1,    // 修仙
        Technology = 2,     // 科技
        Martial = 3,        // 武道
        Arcane = 4          // 奥术
    }

    // Boss类型枚举
    public enum BossType
    {
        Combat = 0,         // 纯战斗
        Puzzle = 1,         // 解谜
        Hybrid = 2          // 混合
    }

    // 职业数据结构
    public class CareerData
    {
        public int CareerID { get; set; }
        public SystemType SystemID { get; set; }
        public int SupportSkillID { get; set; }
        public string CareerName { get; set; }
        
        public CareerData(int id, SystemType system, int skill, string name)
        {
            CareerID = id;
            SystemID = system;
            SupportSkillID = skill;
            CareerName = name;
        }
    }
}


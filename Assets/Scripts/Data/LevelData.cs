using System;

namespace GateRush.Data
{
    [Serializable]
    public sealed class GateDef
    {
        public float x;
        public float width = 2.6f;
        public float mult = 2f;
    }

    [Serializable]
    public sealed class GateRow
    {
        public float z;
        public GateDef[] gates;
    }

    [Serializable]
    public sealed class LevelDefinition
    {
        public int id = 1;
        public int fireCount = 80;
        public int baseHp = 2200;
        public int damagePerUnit = 10;
        public float enemySpawnInterval = 1.1f;
        public int enemyFirstWave = 12;
        public int enemyMax = 40;
        public GateRow[] rows;
        public int rewardGold = 120;
    }

    /// <summary>Tunable numbers that can be replaced from the remote content file.</summary>
    [Serializable]
    public sealed class TuningData
    {
        public int contentVersion = 1;
        public float fireRate = 2f;
        public int maxUnitsPerSide = 220;
        public float unitSpeed = 1.7f;
        public float enemySpeed = 0.95f;
        public float laneHalfWidth = 3.4f;
        public float baseZ = 20f;
        public int baseHp = 2200;
        public int damagePerUnit = 10;
        public float hpGrowthPerLevel = 1.15f;
        public int baseFireCount = 60;
        public int fireCountPerLevel = 6;
        public int rewardGold = 120;
        public int rewardGemsEvery = 3;
    }
}

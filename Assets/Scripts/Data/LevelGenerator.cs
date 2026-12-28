using UnityEngine;

namespace GateRush.Data
{
    /// <summary>
    /// Builds a level from the blueprint formulas: units, gate rows, base health and reward.
    /// The level shape is data (GateRow), the numbers are tuning (TuningData), so a remote
    /// content update can retune everything without a new build.
    /// </summary>
    public static class LevelGenerator
    {
        public static LevelDefinition Build(int level, TuningData tuning)
        {
            var def = new LevelDefinition();
            def.id = level;
            def.fireCount = tuning.baseFireCount + tuning.fireCountPerLevel * (level - 1);
            def.baseHp = Mathf.RoundToInt(tuning.baseHp * Mathf.Pow(tuning.hpGrowthPerLevel, level - 1));
            def.damagePerUnit = tuning.damagePerUnit;
            def.rewardGold = Mathf.RoundToInt(tuning.rewardGold * (1f + 0.08f * (level - 1)));
            def.enemySpawnInterval = Mathf.Max(0.28f, 1.05f - level * 0.02f);
            def.enemyFirstWave = 10 + level;

            bool twoRows = level >= 2;
            if (!twoRows)
            {
                def.rows = new[]
                {
                    new GateRow
                    {
                        z = 7f,
                        gates = new[]
                        {
                            new GateDef { x = -1.7f, width = 2.8f, mult = 2f },
                            new GateDef { x = 1.7f, width = 2.8f, mult = 3f }
                        }
                    },
                    new GateRow
                    {
                        z = 13.5f,
                        gates = new[]
                        {
                            new GateDef { x = -1.7f, width = 2.8f, mult = 4f },
                            new GateDef { x = 1.7f, width = 2.8f, mult = -2f }
                        }
                    }
                };
            }
            else
            {
                float swap = level % 2 == 0 ? 1f : -1f;
                def.rows = new[]
                {
                    new GateRow
                    {
                        z = 7f,
                        gates = new[]
                        {
                            new GateDef { x = -1.7f, width = 2.8f, mult = 2f + (level % 3) },
                            new GateDef { x = 1.7f, width = 2.8f, mult = 3f }
                        }
                    },
                    new GateRow
                    {
                        z = 13.5f,
                        gates = new[]
                        {
                            new GateDef { x = -1.7f * swap, width = 2.8f, mult = 3f + (level % 2) },
                            new GateDef { x = 1.7f * swap, width = 2.8f, mult = -2f - (level % 3) }
                        }
                    }
                };
            }

            return def;
        }
    }
}

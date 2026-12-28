using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.UI;
using GateRush.Util;

namespace GateRush.Gameplay
{
    /// <summary>
    /// The whole level simulation: the cannon's automatic fire, the gate rows, the crowd
    /// running forward, the enemy stream, the 1:1 collisions and the enemy base's health.
    /// </summary>
    public sealed class Battle : MonoBehaviour
    {
        private sealed class GateRuntime
        {
            public float z;
            public float x;
            public float width;
            public float mult;
            public Transform root;
            public Transform panel;
            public Text label;
            public float pulse;
        }

        public LevelDefinition Level;
        public TuningData Tuning;
        public CrowdRenderer Crowd;
        public FxManager Fx;
        public Camera Cam;
        public Transform WorldRoot;
        public Transform CannonMuzzle;
        public Font Font;

        public event Action<int, int> HpChanged;
        public event Action<int> ArmyChanged;
        public event Action<bool> Finished;
        public event Action FiredShot;

        public int BaseHp { get; private set; }
        public int BaseHpMax { get; private set; }
        public int PlayerAlive { get; private set; }
        public int EnemyAlive { get; private set; }
        public int UnitsFired { get; private set; }
        public int Shield { get; private set; }
        public bool Running { get; private set; }
        public float CannonX;
        public float CannonZ = 1.9f;

        private UnitData[] _players;
        private UnitData[] _enemies;
        private int _playerCount;
        private int _enemyCount;
        private int _playerCursor;
        private int _enemyCursor;
        private float _fireTimer;
        private float _spawnTimer;
        private float _time;
        private float _fireInterval;
        private int _spawned;
        private int _lastArmy = -1;
        private int _damage;
        private readonly List<GateRuntime> _gates = new List<GateRuntime>();

        private ThemeConfig Theme { get { return UIFactory.Theme; } }

        public void Begin(LevelDefinition level, TuningData tuning, float fireRate, int shield)
        {
            Level = level;
            Tuning = tuning;
            Shield = Mathf.Max(1, shield);
            _damage = level.damagePerUnit;

            int cap = Mathf.Max(64, tuning.maxUnitsPerSide);
            if (_players == null || _players.Length != cap)
            {
                _players = new UnitData[cap];
                _enemies = new UnitData[cap];
            }
            for (int i = 0; i < cap; i++)
            {
                _players[i].alive = false;
                _enemies[i].alive = false;
            }

            _playerCount = cap;
            _enemyCount = cap;
            _playerCursor = 0;
            _enemyCursor = 0;
            _fireTimer = 0f;
            _spawnTimer = 0f;
            _time = 0f;
            _spawned = 0;
            UnitsFired = 0;
            _fireInterval = 1f / Mathf.Max(0.2f, fireRate);
            BaseHpMax = level.baseHp;
            BaseHp = level.baseHp;
            PlayerAlive = 0;
            EnemyAlive = 0;
            _lastArmy = -1;

            BuildGates();
            Running = true;

            if (HpChanged != null) HpChanged(BaseHp, BaseHpMax);
            if (ArmyChanged != null) ArmyChanged(0);
        }

        public void Stop()
        {
            Running = false;
        }

        private void BuildGates()
        {
            for (int i = 0; i < _gates.Count; i++)
            {
                if (_gates[i].root != null) Destroy(_gates[i].root.gameObject);
            }
            _gates.Clear();

            if (Level.rows == null) return;
            for (int r = 0; r < Level.rows.Length; r++)
            {
                GateRow row = Level.rows[r];
                if (row.gates == null) continue;
                for (int g = 0; g < row.gates.Length; g++)
                {
                    GateDef def = row.gates[g];
                    var runtime = new GateRuntime
                    {
                        z = row.z,
                        x = def.x,
                        width = def.width,
                        mult = def.mult
                    };
                    BuildGateVisual(runtime);
                    _gates.Add(runtime);
                }
            }
        }

        private void BuildGateVisual(GateRuntime g)
        {
            Color fill = Theme.GateFill(g.mult);
            Color edge = Theme.GateEdge(g.mult);

            var root = new GameObject("gate_" + g.mult).transform;
            root.SetParent(WorldRoot, false);
            root.position = new Vector3(g.x, 0f, g.z);
            g.root = root;

            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "panel";
            panel.transform.SetParent(root, false);
            panel.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            panel.transform.localScale = new Vector3(g.width, 2.1f, 0.1f);
            Destroy(panel.GetComponent<Collider>());
            var pmr = panel.GetComponent<MeshRenderer>();
            pmr.sharedMaterial = Mats.Clear(new Color(fill.r, fill.g, fill.b, 0.42f));
            pmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            g.panel = panel.transform;

            BuildBar(root, new Vector3(0f, 2.22f, 0f), g.width + 0.24f, edge);
            BuildBar(root, new Vector3(0f, 0.08f, 0f), g.width + 0.24f, edge);

            for (int s = -1; s <= 1; s += 2)
            {
                var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = "post";
                post.transform.SetParent(root, false);
                post.transform.localPosition = new Vector3(s * (g.width * 0.5f + 0.08f), 1.1f, 0f);
                post.transform.localScale = new Vector3(0.2f, 1.15f, 0.2f);
                Destroy(post.GetComponent<Collider>());
                var mr = post.GetComponent<MeshRenderer>();
                mr.sharedMaterial = Mats.Opaque(Theme.gold, 0.5f);
            }

            var labelGo = new GameObject("gateLabel", typeof(RectTransform));
            labelGo.transform.SetParent(UIFactory.Canvas.transform, false);
            var lrt = (RectTransform)labelGo.transform;
            lrt.sizeDelta = new Vector2(240f, 110f);
            var text = labelGo.AddComponent<Text>();
            text.font = Font;
            text.fontSize = 78;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = g.mult > 0f ? "\u00D7" + Mathf.RoundToInt(g.mult) : "-" + Mathf.RoundToInt(-g.mult);

            var shadowGo = new GameObject("shadow", typeof(RectTransform));
            shadowGo.transform.SetParent(labelGo.transform, false);
            var srt = (RectTransform)shadowGo.transform;
            srt.anchorMin = Vector2.zero;
            srt.anchorMax = Vector2.one;
            srt.offsetMin = new Vector2(3f, -3f);
            srt.offsetMax = new Vector2(3f, -3f);
            var st = shadowGo.AddComponent<Text>();
            st.font = Font;
            st.fontSize = 78;
            st.fontStyle = FontStyle.Bold;
            st.alignment = TextAnchor.MiddleCenter;
            st.color = new Color(0f, 0f, 0f, 0.55f);
            st.text = text.text;
            st.horizontalOverflow = HorizontalWrapMode.Overflow;
            st.verticalOverflow = VerticalWrapMode.Overflow;

            var wl = labelGo.AddComponent<WorldLabel>();
            wl.cam = Cam;
            wl.worldPosition = new Vector3(g.x, 0f, g.z);
            wl.worldOffset = new Vector3(0f, 1.25f, 0f);
            g.label = text;
        }

        private void BuildBar(Transform parent, Vector3 localPos, float width, Color color)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = "bar";
            bar.transform.SetParent(parent, false);
            bar.transform.localPosition = localPos;
            bar.transform.localScale = new Vector3(width, 0.16f, 0.24f);
            Destroy(bar.GetComponent<Collider>());
            var mr = bar.GetComponent<MeshRenderer>();
            mr.sharedMaterial = Mats.Opaque(color, 0.55f);
        }

        private void Update()
        {
            if (Running) Step(Time.deltaTime);
            else Draw();
        }

        public void Step(float dt)
        {
            if (!Running) return;
            _time += dt;

            FireTick(dt);
            SpawnTick(dt);
            MovePlayers(dt);
            MoveEnemies(dt);
            ResolveCombat();
            UpdateGatePulse(dt);
            PushCounters();
            Draw();
        }

        private void FireTick(float dt)
        {
            if (UnitsFired >= Level.fireCount) return;
            _fireTimer += dt;
            int guard = 0;
            while (_fireTimer >= _fireInterval && UnitsFired < Level.fireCount && guard < 8)
            {
                _fireTimer -= _fireInterval;
                guard++;
                FireOne();
            }
        }

        private void FireOne()
        {
            UnitsFired++;
            float x = Mathf.Clamp(CannonX + UnityEngine.Random.Range(-2.2f, 2.2f), -Tuning.laneHalfWidth + 0.3f, Tuning.laneHalfWidth - 0.3f);
            SpawnPlayer(x, CannonZ + 0.6f);
            if (Fx != null)
            {
                Vector3 muzzle = CannonMuzzle != null ? CannonMuzzle.position : new Vector3(x, 1.1f, CannonZ);
                Fx.MuzzleFlash(muzzle);
                Fx.Shake(0.012f, 0.06f);
            }
            if (FiredShot != null) FiredShot();
        }

        private void SpawnPlayer(float x, float z)
        {
            for (int i = 0; i < _playerCount; i++)
            {
                int idx = (_playerCursor + i) % _playerCount;
                if (_players[idx].alive) continue;
                _players[idx].alive = true;
                _players[idx].pos = new Vector3(x, 0.55f, z);
                _players[idx].prevZ = z;
                _players[idx].speed = Tuning.unitSpeed * UnityEngine.Random.Range(0.94f, 1.06f);
                _players[idx].bobPhase = UnityEngine.Random.Range(0f, 6.28f);
                _players[idx].scale = UnityEngine.Random.Range(0.46f, 0.56f);
                _playerCursor = (idx + 1) % _playerCount;
                return;
            }
        }

        private void SpawnEnemy(float x, float z)
        {
            for (int i = 0; i < _enemyCount; i++)
            {
                int idx = (_enemyCursor + i) % _enemyCount;
                if (_enemies[idx].alive) continue;
                _enemies[idx].alive = true;
                _enemies[idx].pos = new Vector3(x, 0.55f, z);
                _enemies[idx].prevZ = z;
                _enemies[idx].speed = Tuning.enemySpeed * UnityEngine.Random.Range(0.92f, 1.08f);
                _enemies[idx].bobPhase = UnityEngine.Random.Range(0f, 6.28f);
                _enemies[idx].scale = UnityEngine.Random.Range(0.42f, 0.52f);
                _enemyCursor = (idx + 1) % _enemyCount;
                return;
            }
        }

        private void SpawnTick(float dt)
        {
            int totalEnemies = Level.enemyFirstWave + Mathf.RoundToInt(Level.fireCount * 0.55f);
            if (_spawned >= totalEnemies) return;

            _spawnTimer += dt;
            float interval = Mathf.Max(0.12f, Level.enemySpawnInterval);
            int guard = 0;
            while (_spawnTimer >= interval && _spawned < totalEnemies && guard < 6)
            {
                _spawnTimer -= interval;
                guard++;
                _spawned++;
                float x = UnityEngine.Random.Range(-Tuning.laneHalfWidth + 0.4f, Tuning.laneHalfWidth - 0.4f);
                float z = Tuning.baseZ - 1.2f - UnityEngine.Random.Range(0f, 2.6f);
                SpawnEnemy(x, z);
            }
        }

        private void MovePlayers(float dt)
        {
            Separate(_players, _playerCount, 0.85f);
            for (int i = 0; i < _playerCount; i++)
            {
                if (!_players[i].alive) continue;
                float prevZ = _players[i].pos.z;
                _players[i].prevZ = prevZ;
                _players[i].pos.z += _players[i].speed * dt;

                for (int g = 0; g < _gates.Count; g++)
                {
                    GateRuntime gate = _gates[g];
                    if (prevZ < gate.z && _players[i].pos.z >= gate.z &&
                        Mathf.Abs(_players[i].pos.x - gate.x) <= gate.width * 0.5f)
                    {
                        ApplyGate(gate, i);
                        break;
                    }
                }

                if (!_players[i].alive) continue;

                if (_players[i].pos.z >= Tuning.baseZ - 0.9f)
                {
                    HitBase(i);
                }
            }
        }

        private void ApplyGate(GateRuntime gate, int index)
        {
            gate.pulse = 1f;
            Vector3 at = _players[index].pos;

            if (gate.mult > 1f)
            {
                int extra = Mathf.RoundToInt(gate.mult) - 1;
                if (Fx != null)
                {
                    Fx.Float(at, "\u00D7" + Mathf.RoundToInt(gate.mult), Theme.gateGood, 46, 1.3f);
                    Fx.Burst(at, Theme.gateGood, 5, 1.8f);
                }
                for (int k = 0; k < extra; k++)
                {
                    SpawnPlayer(at.x + UnityEngine.Random.Range(-0.55f, 0.55f), at.z - UnityEngine.Random.Range(0.1f, 0.5f));
                }
            }
            else if (gate.mult < 0f)
            {
                int loss = Mathf.RoundToInt(-gate.mult);
                if (Fx != null)
                {
                    Fx.Float(at, "-" + loss, Theme.gateBad, 46, 1.3f);
                    Fx.Burst(at, Theme.gateBad, 6, 2.2f);
                    Fx.Shake(0.05f, 0.18f);
                }
                KillNearest(index, loss);
            }
        }

        private void KillNearest(int index, int count)
        {
            _players[index].alive = false;
            count--;
            Vector3 at = _players[index].pos;
            for (int c = 0; c < count; c++)
            {
                int best = -1;
                float bestDist = 6f;
                for (int i = 0; i < _playerCount; i++)
                {
                    if (!_players[i].alive) continue;
                    float d = (_players[i].pos - at).sqrMagnitude;
                    if (d < bestDist)
                    {
                        bestDist = d;
                        best = i;
                    }
                }
                if (best < 0) break;
                _players[best].alive = false;
            }
        }

        /// <summary>Keeps units from stacking into one solid mass: nearby units push apart.</summary>
        private void Separate(UnitData[] units, int count, float radius)
        {
            float r2 = radius * radius;
            for (int i = 0; i < count; i++)
            {
                if (!units[i].alive) continue;
                for (int j = i + 1; j < count; j++)
                {
                    if (!units[j].alive) continue;
                    Vector3 d = units[j].pos - units[i].pos;
                    d.y = 0f;
                    float sq = d.x * d.x + d.z * d.z;
                    if (sq >= r2 || sq < 0.0001f) continue;
                    float dist = Mathf.Sqrt(sq);
                    Vector3 push = d / dist * ((radius - dist) * 0.5f);
                    units[i].pos -= push;
                    units[j].pos += push;
                }
            }
        }

        private void MoveEnemies(float dt)
        {
            Separate(_enemies, _enemyCount, 0.95f);
            for (int i = 0; i < _enemyCount; i++)
            {
                if (!_enemies[i].alive) continue;
                _enemies[i].pos.z -= _enemies[i].speed * dt;
                if (_enemies[i].pos.z <= CannonZ + 0.7f)
                {
                    _enemies[i].alive = false;
                    Shield--;
                    if (Fx != null)
                    {
                        Fx.Burst(_enemies[i].pos, Theme.enemyBody, 10, 2.6f);
                        Fx.Float(_enemies[i].pos, "-1", Theme.enemyBody, 44, 1.2f);
                        Fx.Shake(0.3f, 0.5f);
                    }
                    if (Shield <= 0)
                    {
                        Finish(false);
                        return;
                    }
                }
            }
        }

        private void ResolveCombat()
        {
            float frontier = float.MaxValue;
            for (int i = 0; i < _enemyCount; i++)
            {
                if (_enemies[i].alive && _enemies[i].pos.z < frontier) frontier = _enemies[i].pos.z;
            }
            if (frontier == float.MaxValue) return;

            for (int i = 0; i < _playerCount; i++)
            {
                if (!_players[i].alive) continue;
                Vector3 p = _players[i].pos;
                if (p.z < frontier - 0.6f) continue;

                int best = -1;
                float bestDx = 0.55f;
                for (int j = 0; j < _enemyCount; j++)
                {
                    if (!_enemies[j].alive) continue;
                    Vector3 e = _enemies[j].pos;
                    if (Mathf.Abs(e.z - p.z) > 1.0f) continue;
                    float dx = Mathf.Abs(e.x - p.x);
                    if (dx < bestDx)
                    {
                        bestDx = dx;
                        best = j;
                    }
                }

                if (best >= 0)
                {
                    _players[i].alive = false;
                    _enemies[best].alive = false;
                    if (Fx != null)
                    {
                        Fx.Burst(new Vector3((p.x + _enemies[best].pos.x) * 0.5f, 0.7f, p.z), Theme.cream, 3, 1.6f);
                        Fx.Shake(0.018f, 0.1f);
                    }
                }
            }
        }

        private void HitBase(int index)
        {
            Vector3 at = _players[index].pos;
            _players[index].alive = false;
            BaseHp = Mathf.Max(0, BaseHp - _damage);
            if (Fx != null)
            {
                Fx.Float(new Vector3(at.x, 1.2f, Tuning.baseZ - 1.4f), "-" + _damage, Theme.hpFill, 42, 1.1f);
                Fx.Burst(new Vector3(at.x, 0.9f, Tuning.baseZ - 1.2f), Theme.gold, 4, 1.8f);
                Fx.Shake(0.03f, 0.12f);
            }
            if (HpChanged != null) HpChanged(BaseHp, BaseHpMax);
            if (BaseHp <= 0) Finish(true);
        }

        private void UpdateGatePulse(float dt)
        {
            for (int i = 0; i < _gates.Count; i++)
            {
                GateRuntime g = _gates[i];
                if (g.pulse > 0f) g.pulse = Mathf.Max(0f, g.pulse - dt * 2.2f);
                if (g.panel != null)
                {
                    float s = 1f + Mathf.Sin(_time * 3f + i) * 0.03f + g.pulse * 0.18f;
                    g.panel.localScale = new Vector3(g.width, 2.1f * s, 0.1f);
                }
            }
        }

        private void PushCounters()
        {
            int alive = 0;
            for (int i = 0; i < _playerCount; i++) if (_players[i].alive) alive++;
            PlayerAlive = alive;

            int enemies = 0;
            for (int i = 0; i < _enemyCount; i++) if (_enemies[i].alive) enemies++;
            EnemyAlive = enemies;

            if (alive != _lastArmy)
            {
                _lastArmy = alive;
                if (ArmyChanged != null) ArmyChanged(alive);
            }
        }

        private void Draw()
        {
            if (Crowd == null) return;
            Crowd.Draw(_players, _playerCount, true, _time);
            Crowd.Draw(_enemies, _enemyCount, false, _time);
        }

        private void Finish(bool won)
        {
            if (!Running) return;
            Running = false;
            if (Finished != null) Finished(won);
        }

        /// <summary>Used by the screenshot build to show a lived-in battle frame.</summary>
        public void FastForward(float seconds)
        {
            float step = 1f / 30f;
            int steps = Mathf.Clamp(Mathf.RoundToInt(seconds / step), 1, 2000);
            for (int i = 0; i < steps && Running; i++) Step(step);
        }

        public float Progress { get { return Level.fireCount <= 0 ? 0f : UnitsFired / (float)Level.fireCount; } }
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using GateRush.Content;
using GateRush.Data;
using GateRush.Gameplay;
using GateRush.UI;
using GateRush.Util;

namespace GateRush.Core
{
    public enum ScreenState
    {
        Splash,
        Home,
        Battle,
        Result,
        Upgrade,
        Cards
    }

    /// <summary>Owns the camera, the world, the UI and the flow between screens.</summary>
    public sealed class GameRoot : MonoBehaviour
    {
        public static GameRoot I;

        public ThemeConfig Theme;
        public SaveData Save;
        public TuningData Tuning;
        public Camera Cam;
        public Canvas Canvas;
        public Font UiFont;
        public WorldBuilder World;
        public Battle Battle;
        public CrowdRenderer Crowd;
        public FxManager Fx;
        public ContentService Content;

        public SplashScreen Splash;
        public HomeScreen Home;
        public HudScreen Hud;
        public ResultScreen Result;
        public UpgradeScreen Upgrades;
        public CardsScreen Cards;

        public ScreenState State { get; private set; }
        public int LevelNumber = 1;

        private Vector3 _camPos;
        private Quaternion _camRot;
        private float _camFov;
        private float _camPosTarget;
        private float _cannonTargetX;
        private int _shield = 1;
        private string _capture;
        private bool _captureMode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (I != null) return;
            var go = new GameObject("GateRush");
            go.AddComponent<GameRoot>();
        }

        private void Awake()
        {
            I = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            Theme = ThemeConfig.Instance;
            Save = SaveSystem.Load();
            Content = new ContentService();
            Tuning = Content.Tuning;
            LevelNumber = Mathf.Max(1, Save.level);

            BuildCamera();
            BuildCanvas();

            // CC0 models are imported prefabs in Resources; load the handles before the world.
            GateRush.Gameplay.PropLibrary.LoadAll();

            BuildWorld();
            BuildGameplay();
            BuildUi();

            _capture = DetectCapture();
            _captureMode = !string.IsNullOrEmpty(_capture);
            Debug.LogError("[GateRush] boot capture='" + (_capture ?? "null") + "' url='" + Application.absoluteURL + "'");
            if (!_captureMode)
            {
                GoSplash();
                ShowDebugUrl();
            }
            else
            {
                EnterCapture(_capture);
            }
        }

        private void BuildCamera()
        {
            var camGo = new GameObject("MainCamera");
            camGo.tag = "MainCamera";
            Cam = camGo.AddComponent<Camera>();
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = Theme.skyTop;
            Cam.nearClipPlane = 0.2f;
            Cam.farClipPlane = 400f;
            Cam.allowHDR = false;
            Cam.allowMSAA = true;
            camGo.AddComponent<AudioListener>();

            _camPos = new Vector3(0f, 7.6f, -11.2f);
            _camRot = Quaternion.Euler(13f, 0f, 0f);
            _camFov = 50f;
            ApplyCamera();
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas = canvasGo.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                es.transform.SetParent(transform, false);
            }

            UiFont = Resources.Load<Font>("Fonts/Amiri-Regular");
            if (UiFont == null) UiFont = Resources.Load<Font>("Fonts/Tajawal-Regular");
            if (UiFont == null)
            {
                try { UiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
                catch (Exception) { UiFont = null; }
            }
            if (UiFont == null) Debug.LogError("[GateRush] No UI font found.");

            UIFactory.Theme = Theme;
            UIFactory.Font = UiFont;
            UIFactory.Canvas = Canvas;
            BuildVignette(Canvas);
        }

        /// <summary>Soft dark corners so the flat low-poly world reads deeper.</summary>
        private static void BuildVignette(Canvas canvas)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    float a = Mathf.Clamp01((d - 0.55f) / 0.55f);
                    a = Mathf.Pow(a, 1.6f) * 0.55f;
                    tex.SetPixel(x, y, new Color(0.04f, 0.03f, 0.02f, a));
                }
            }
            tex.Apply();

            var go = new GameObject("vignette", typeof(RectTransform));
            go.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<RawImage>();
            img.texture = tex;
            img.raycastTarget = false;
        }

        private void BuildWorld()
        {
            var go = new GameObject("World");
            go.transform.SetParent(transform, false);
            World = go.AddComponent<WorldBuilder>();
            World.Build(Theme, Tuning.baseZ, Tuning.laneHalfWidth);
        }

        private void BuildGameplay()
        {
            var crowdGo = new GameObject("Crowd");
            crowdGo.transform.SetParent(transform, false);
            Crowd = crowdGo.AddComponent<CrowdRenderer>();

            var probe = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Mesh capsule = probe.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.Destroy(probe);

            // Real soldier model when the CC0 pack is present, capsule otherwise.
            Mesh unitMesh = GateRush.Gameplay.PropLibrary.FirstMesh("Characters/character-medium");
            bool usingModel = unitMesh != null;
            if (!usingModel) unitMesh = capsule;

            Texture2D playerSkin = Resources.Load<Texture2D>("Skins/pharaoh-guard");
            Texture2D enemySkin = Resources.Load<Texture2D>("Skins/pharaoh-enemy");
            // The unit set decides the models; a new enemy type is a .glb plus a catalog line.
            var playerSet = GateRush.Data.UnitCatalog.Pharaoh;
            var enemySet = GateRush.Data.UnitCatalog.ForLevel(LevelNumber);
            bool playerOk, enemyOk;
            Material[] playerMats, enemyMats;
            Mesh[] playerMeshes = GateRush.Data.UnitCatalog.LoadMeshes(playerSet, out playerOk, out playerMats);
            Mesh[] enemyMeshes = GateRush.Data.UnitCatalog.LoadMeshes(enemySet, out enemyOk, out enemyMats);
            Crowd.SkinnedModels = playerSet.models;
            Crowd.EnemySkinnedModels = enemySet.models;
            Crowd.SkinnedCount = 44;
            // Polyfork characters are vertex-coloured with no texture, so give the crowd a
            // shader that actually reads COLOR_0 instead of the model's glTF material.
            playerMats = new Material[Mathf.Max(1, playerMeshes.Length)];
            for (int i = 0; i < playerMats.Length; i++) playerMats[i] = Mats.VertexColor();
            enemyMats = new Material[Mathf.Max(1, enemyMeshes.Length)];
            for (int i = 0; i < enemyMats.Length; i++) enemyMats[i] = Mats.VertexColor();
            if (playerMeshes.Length > 0) { Crowd.PlayerVariants = playerMeshes; Crowd.PlayerVariantMats = playerMats; }
            if (enemyMeshes.Length > 0) { Crowd.EnemyVariants = enemyMeshes; Crowd.EnemyVariantMats = enemyMats; }

            Material playerMat = playerSkin != null
                ? Mats.InstancedTextured(Color.white, playerSkin)
                : Mats.Instanced(Theme.playerBody);
            Material enemyMat = enemySet.id == "mummy"
                ? Mats.Instanced(new Color(0.93f, 0.90f, 0.82f))
                : enemySkin != null
                    ? Mats.InstancedTextured(new Color(1f, 0.92f, 0.9f), enemySkin)
                    : Mats.Instanced(Theme.enemyBody);
            Debug.LogError("[GateRush] unit sets: player=" + playerSet.id + " (" + playerMeshes.Length + " models) enemy=" +
                enemySet.id + " (" + enemyMeshes.Length + " models) skins=" + (playerSkin != null) + "/" + (enemySkin != null));
            Crowd.Init(unitMesh, playerMat, enemyMat, Cam);
            Crowd.UniformScale = usingModel ? 2.7f : 1f;
            Debug.LogError("[GateRush] crowd mesh: " + (usingModel ? "character-medium" : "capsule"));

            var fxGo = new GameObject("Fx");
            fxGo.transform.SetParent(transform, false);
            Fx = fxGo.AddComponent<FxManager>();
            Fx.Cam = Cam;
            Fx.Canvas = Canvas;
            Fx.Theme = Theme;
            Fx.Font = UiFont;
            Fx.WorldRoot = fxGo.transform;
            Fx.Init();

            var battleGo = new GameObject("Battle");
            battleGo.transform.SetParent(transform, false);
            Battle = battleGo.AddComponent<Battle>();
            Battle.Crowd = Crowd;
            Battle.Fx = Fx;
            Battle.Cam = Cam;
            Battle.WorldRoot = World.transform;
            Battle.CannonMuzzle = World.CannonMuzzle;
            Battle.Font = UiFont;
            Battle.HpChanged += OnHpChanged;
            Battle.ArmyChanged += OnArmyChanged;
            Battle.Finished += OnBattleFinished;
        }

        private void BuildUi()
        {
            Splash = new SplashScreen();
            Splash.Create(Canvas.transform, "Splash");

            Home = new HomeScreen();
            Home.Create(Canvas.transform, "Home");
            Home.OnPlay += () => StartLevel(LevelNumber);
            Home.OnUpgrade += OpenUpgrades;
            Home.OnCards += OpenCards;
            Home.OnShop += () => { };
            Home.OnSettings += () => { };

            Hud = new HudScreen();
            Hud.Create(Canvas.transform, "Hud");
            Hud.OnPause += TogglePause;

            Result = new ResultScreen();
            Result.Create(Canvas.transform, "Result");
            Result.OnNext += OnResultNext;
            Result.OnHome += GoHome;
            Result.OnRevive += OnRevive;

            Upgrades = new UpgradeScreen();
            Upgrades.Create(Canvas.transform, "Upgrades");
            Upgrades.OnClose += GoHome;
            Upgrades.OnBuy += BuyUpgrade;

            Cards = new CardsScreen();
            Cards.Create(Canvas.transform, "Cards");
            Cards.OnClose += GoHome;
            Cards.OnOpenChest += OpenChest;
        }

        // ---------- flow ----------

        public void GoSplash()
        {
            State = ScreenState.Splash;
            HideAll();
            Splash.Show();
            Splash.SetProgress(0.12f);
            PoseSplash();
            if (!_captureMode) StartCoroutine(SplashRoutine());
        }

        private IEnumerator SplashRoutine()
        {
            float elapsed = 0f;
            string status = "جاري التحميل...";
            bool done = false;

            StartCoroutine(Content.CheckForUpdates(s => { status = s; done = true; }, 2.5f));

            while (elapsed < 2.4f)
            {
                elapsed += Time.unscaledDeltaTime;
                Splash.SetProgress(Mathf.Lerp(0.12f, done ? 1f : 0.82f, elapsed / 2.4f));
                Splash.SetStatus(status);
                yield return null;
            }

            Tuning = Content.Tuning;
            GoHome();
        }

        public void GoHome()
        {
            State = ScreenState.Home;
            Battle.Stop();
            HideAll();
            Home.Refresh(Save);
            Home.Show();
            PoseHome();
            WebGlBridge.Ready("home");
            World.CannonRig.position = new Vector3(0f, 0f, 1.9f);
        }

        public void StartLevel(int level)
        {
            LevelNumber = Mathf.Max(1, level);
            LevelDefinition def = LevelGenerator.Build(LevelNumber, Tuning);
            _shield = 1 + Save.baseHpLevel;

            float rate = Tuning.fireRate + Save.fireRateLevel * 0.5f;
            def.damagePerUnit = Tuning.damagePerUnit + Save.powerLevel * 2;

            HideAll();
            Hud.Show();
            Hud.SetLevel(LevelNumber);
            Hud.SetCurrencies(Save.gold, Save.gems);
            Hud.SetArmy(0);
            Hud.SetHp(def.baseHp, def.baseHp);
            State = ScreenState.Battle;

            Battle.CannonX = 0f;
            _cannonTargetX = 0f;
            Battle.Begin(def, Tuning, rate, _shield);
            PoseBattle();
        }

        private void OnHpChanged(int hp, int max)
        {
            Hud.SetHp(hp, max);
        }

        private void OnArmyChanged(int count)
        {
            Hud.SetArmy(count);
        }

        private void OnBattleFinished(bool won)
        {
            if (State != ScreenState.Battle) return;

            int stars = won ? StarsFor(Battle) : 0;
            float income = 1f + Save.incomeLevel * 0.15f;
            int gold = won
                ? Mathf.RoundToInt(Battle.Level.rewardGold * (0.7f + 0.15f * stars) * income)
                : Mathf.RoundToInt(Battle.Level.rewardGold * 0.2f * income);

            Save.gold += gold;
            Save.lastGoldReward = gold;
            if (won)
            {
                Save.totalStars += stars;
                Save.level = Mathf.Max(Save.level, LevelNumber + 1);
                Save.maxLevel = Mathf.Max(Save.maxLevel, Save.level);
            }
            SaveSystem.Save();

            State = ScreenState.Result;
            Hud.Hide();
            Result.Show(won, stars, gold, Save.gems >= 30, 30);
        }

        private static int StarsFor(Battle battle)
        {
            float remaining = battle.BaseHp / (float)Mathf.Max(1, battle.BaseHpMax);
            if (battle.BaseHp <= 0) return 3;
            if (remaining < 0.34f) return 3;
            if (remaining < 0.67f) return 2;
            return 1;
        }

        private void OnResultNext()
        {
            if (Result != null && Battle != null && Battle.BaseHp <= 0)
            {
                StartLevel(LevelNumber + 1);
            }
            else
            {
                StartLevel(LevelNumber);
            }
        }

        private void OnRevive()
        {
            if (Save.gems < 30) return;
            Save.gems -= 30;
            SaveSystem.Save();
            StartLevel(LevelNumber);
        }

        private void OpenUpgrades()
        {
            State = ScreenState.Upgrade;
            Upgrades.Show(Save);
        }

        private void OpenCards()
        {
            State = ScreenState.Cards;
            Cards.Show(Save.gold);
        }

        private void BuyUpgrade(int track)
        {
            int level = TrackLevel(track);
            int cost = UpgradeScreen.Cost(level);
            if (Save.gold < cost) return;

            Save.gold -= cost;
            switch (track)
            {
                case 0: Save.fireRateLevel++; break;
                case 1: Save.powerLevel++; break;
                case 2: Save.baseHpLevel++; break;
                default: Save.incomeLevel++; break;
            }
            SaveSystem.Save();
            Upgrades.Show(Save);
        }

        private int TrackLevel(int track)
        {
            switch (track)
            {
                case 0: return Save.fireRateLevel;
                case 1: return Save.powerLevel;
                case 2: return Save.baseHpLevel;
                default: return Save.incomeLevel;
            }
        }

        private void OpenChest()
        {
            if (Save.gold < 250)
            {
                Cards.Toast("مش معاك ذهب كفاية");
                return;
            }
            Save.gold -= 250;
            Save.cardsOpened++;
            SaveSystem.Save();
            Cards.Show(Save.gold);
            Cards.Toast("فتحت صندوق: كارت جديد");
        }

        private void TogglePause()
        {
            if (State != ScreenState.Battle) return;
            GoHome();
        }

        private void HideAll()
        {
            Splash.Hide();
            Home.Hide();
            Hud.Hide();
            Result.Hide();
            Upgrades.Hide();
            Cards.Hide();
        }

        // ---------- camera ----------

        private void PoseHome()
        {
            _camPos = new Vector3(0f, 7.6f, -11.2f);
            _camRot = Quaternion.Euler(13f, 0f, 0f);
            _camFov = 50f;
        }

        /// <summary>Lower hero framing for the splash, so the pyramids, temple and cannon fill the frame.</summary>
        private void PoseSplash()
        {
            _camPos = new Vector3(0f, 5.6f, -15.5f);
            _camRot = Quaternion.Euler(9f, 0f, 0f);
            _camFov = 54f;
        }

        private void PoseBattle()
        {
            _camPos = new Vector3(0f, 11.4f, -9.8f);
            _camRot = Quaternion.Euler(30f, 0f, 0f);
            _camFov = 45f;
        }

        private void ApplyCamera()
        {
            Cam.transform.position = _camPos;
            Cam.transform.rotation = _camRot;
            Cam.fieldOfView = _camFov;
        }

        // ---------- loop ----------

        private void Update()
        {
            float dt = Time.deltaTime;

            if (State == ScreenState.Battle)
            {
                ReadDrag();
                float x = Mathf.Lerp(Battle.CannonX, _cannonTargetX, Mathf.Clamp01(dt * 16f));
                Battle.CannonX = x;
                if (World.CannonRig != null) World.CannonRig.position = new Vector3(x, 0f, 1.9f);
            }
        }

        private void ReadDrag()
        {
            bool dragging = false;
            Vector3 pointer = Vector3.zero;

            if (Input.touchCount > 0)
            {
                dragging = true;
                pointer = Input.GetTouch(0).position;
            }
            else if (Input.GetMouseButton(0))
            {
                dragging = true;
                pointer = Input.mousePosition;
            }

            if (!dragging) return;

            float n = Mathf.Clamp01(pointer.x / Mathf.Max(1f, Screen.width));
            float half = Tuning.laneHalfWidth - 0.5f;
            _cannonTargetX = Mathf.Lerp(-half, half, n);
        }

        private void LateUpdate()
        {
            Vector3 target = _camPos;
            if (Fx != null) target += Fx.ShakeOffset();
            Cam.transform.position = Vector3.Lerp(Cam.transform.position, target, Time.deltaTime * 6f);
            Cam.transform.rotation = Quaternion.Slerp(Cam.transform.rotation, _camRot, Time.deltaTime * 6f);
            Cam.fieldOfView = Mathf.Lerp(Cam.fieldOfView, _camFov, Time.deltaTime * 6f);
        }

        // ---------- screenshot mode ----------

        private void ShowDebugUrl()
        {
            if (string.IsNullOrEmpty(Application.absoluteURL)) return;
            Text label = UIFactory.Label(Canvas.transform, "URL: " + Application.absoluteURL, 22, new Color(1f, 0.3f, 0.3f, 1f), TextAnchor.UpperLeft, true);
            UIFactory.At(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -10f), new Vector2(1000f, 40f));
            label.transform.SetAsLastSibling();
        }

        private static string DetectCapture()
        {
            string fromJs = WebGlBridge.CaptureParam();
            if (!string.IsNullOrEmpty(fromJs)) return fromJs;

            string url = Application.absoluteURL;
            if (!string.IsNullOrEmpty(url))
            {
                int i = url.IndexOf("capture=", StringComparison.Ordinal);
                if (i >= 0)
                {
                    int start = i + "capture=".Length;
                    int end = url.IndexOf('&', start);
                    return end < 0 ? url.Substring(start) : url.Substring(start, end - start);
                }
            }

            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-capture" && i + 1 < args.Length) return args[i + 1];
            }
            return null;
        }

        private void EnterCapture(string mode)
        {
            switch (mode)
            {
                case "splash":
                    GoSplash();
                    Splash.SetProgress(0.64f);
                    Splash.SetStatus("جاري التحميل...");
                    break;

                case "home":
                    Save.gold = 12450;
                    Save.gems = 326;
                    Save.level = 12;
                    LevelNumber = 12;
                    GoHome();
                    break;

                case "game":
                    LevelNumber = 12;
                    StartLevel(LevelNumber);
                    // A few seconds in, both armies are mid-lane and the gates are still visible.
                    Battle.FastForward(5f);
                    break;

                case "win":
                    LevelNumber = 12;
                    StartLevel(LevelNumber);
                    Battle.FastForward(4f);
                    Battle.Stop();
                    State = ScreenState.Result;
                    Hud.Hide();
                    Result.Show(true, 3, 1250, false, 30);
                    break;

                case "loss":
                    LevelNumber = 12;
                    StartLevel(LevelNumber);
                    Battle.FastForward(4f);
                    Battle.Stop();
                    State = ScreenState.Result;
                    Hud.Hide();
                    Result.Show(false, 0, 120, true, 30);
                    break;

                case "upgrade":
                    Save.gold = 12450;
                    GoHome();
                    OpenUpgrades();
                    break;

                case "cards":
                    Save.gold = 12450;
                    GoHome();
                    OpenCards();
                    break;
            }

            WebGlBridge.Ready(mode);
        }
    }
}

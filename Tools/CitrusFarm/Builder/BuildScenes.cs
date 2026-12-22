// 제목 씬과 농장 씬을 만들어 빌드 목록에 더하는 에디터 스크립트. 기존 씬은 건드리지 않는다.
namespace CitrusFarm.Builder
{
    using System.Collections.Generic;
    using System.Linq;
    using CitrusFarm.Domain;
    using TMPro;
    using UnityEditor;
    using UnityEditor.SceneManagement;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem.UI;
    using UnityEngine.SceneManagement;
    using UnityEngine.UI;

    public static class BuildScenes
    {
        private const string TitlePath = "Assets/00_Scene/CitrusTitleScene.unity";
        private const string FarmPath = "Assets/00_Scene/CitrusFarmScene.unity";
        private const string EffectRoot = "Effect/CitrusFarm";

        // 상점이 차지하는 너비
        private const float ShopWidth = 630f;

        public static string Run()
        {
            if (SceneManager.GetActiveScene().isDirty)
            {
                return "중단: 열려 있는 씬에 저장하지 않은 변경이 있습니다.";
            }

            BuildTitle();
            BuildFarm();
            AddToBuild(TitlePath, FarmPath);
            EditorSceneManager.OpenScene(TitlePath);
            return "씬 완료";
        }

        private static void AddToBuild(params string[] paths)
        {
            // 기존 순서는 그대로 두고 뒤에 더한다
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            foreach (string path in paths.Where(path => scenes.All(scene => scene.path != path)))
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---------------------------------------------------------------- 제목 씬
        private static void BuildTitle()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera camera = CreateCamera();

            // 씬이 바뀌어도 남는 두 오브젝트는 루트에 둔다
            Kit.Set(new GameObject("FarmSession").AddComponent<FarmSession>(), ("_serverConfig", Kit.Data<ServerConfigSO>("ServerConfig")));
            CreateAudio();

            // 배경과 욕조에 앉은 카피바라
            Transform game = new GameObject("--- Game ---").transform;
            Kit.Renderer("Background", game, 0f, 0f, 1f, Background("green"), -100);
            Kit.Renderer("Tree", game, -8.1f, -0.2f, 0.95f, Kit.Ingame("building_tree"), -20);
            Kit.Renderer("Greenhouse", game, -0.4f, -0.35f, 0.72f, Kit.Ingame("building_greenhouse"), -20);
            Kit.Renderer("Airship", game, 0.75f, 1.75f, 0.55f, Kit.Ingame("building_airship"), -30).gameObject.AddComponent<FloatingMotion>();
            Kit.Renderer("DuckLeft", game, -7.4f, -3.7f, 0.5f, Kit.Ingame("building_duck"), 30);
            Kit.Renderer("DuckRight", game, -1.0f, -3.5f, 0.56f, Kit.Ingame("building_duck"), 30);
            CreateBather(game, -4.3f, -2.5f, 1.05f, out _);
            Instantiate($"{EffectRoot}/SparkleParticle", game).GetComponent<ParticleSystem>().Let(particle =>
            {
                ParticleSystem.MainModule main = particle.main;
                main.playOnAwake = true;
            });

            Transform ui = new GameObject("--- UI ---").transform;
            CreateEventSystem(ui);
            RectTransform canvas = CreateCanvas("TitleCanvas", ui, camera, 600);
            RectTransform fader = CreateCanvas("FaderCanvas", ui, camera, 2000);
            UI_SceneFader sceneFader = CreateFader(fader);

            // 왼쪽 위의 제목
            Kit.Picture(Kit.Anchor(Kit.Box("Logo", canvas, 90f, 34f, 900f, 344f), 0.5f, 0.5f), Kit.Ui("logo"));

            // 오른쪽의 로그인 칸
            RectTransform panel = Kit.Anchor(Kit.Box("LoginPanel", canvas, 1160f, 120f, 640f, 850f), 0.5f, 0.5f);
            Kit.Picture(panel, Kit.Ui("popup_frame"), null, true);
            TextMeshProUGUI title = Ribbon(panel, 640f, "농장 들어가기");
            (TMP_InputField email, _) = Input(panel, "EmailInput", 132f, "이메일", TMP_InputField.ContentType.EmailAddress);
            (TMP_InputField password, _) = Input(panel, "PasswordInput", 246f, "비밀번호 (6자 이상)", TMP_InputField.ContentType.Password);
            (TMP_InputField confirm, _) = Input(panel, "ConfirmInput", 360f, "비밀번호 확인", TMP_InputField.ContentType.Password);
            TextMeshProUGUI message = Kit.Text(Kit.Box("MessageText", panel, 60f, 462f, 520f, 64f), string.Empty, 24f, Kit.Soft).Fit(15f);
            message.textWrappingMode = TextWrappingModes.Normal;
            (Button submit, TextMeshProUGUI submitText) = Kit.TextButton("SubmitButton", panel, 70f, 532f, 500f, 104f, "시작하기", "button_orange", 40f);
            (Button mode, TextMeshProUGUI modeText) = Kit.TextButton("ModeButton", panel, 120f, 648f, 400f, 76f, "처음이에요, 가입할래요", "button_green", 26f);
            RectTransform progress = Kit.Box("Progress", panel, 70f, 566f, 500f, 40f);
            UI_Gauge gauge = Kit.Gauge(progress, new Color32(255, 159, 46, 255), 2f);
            TextMeshProUGUI server = Kit.Text(Kit.Box("ServerText", panel, 50f, 736f, 540f, 34f), string.Empty, 20f, Kit.Soft).Fit(13f);
            (Button retry, _) = Kit.TextButton("RetryButton", panel, 230f, 772f, 180f, 56f, "다시 시도", "button_gray", 22f);
            Kit.Set(
                panel.gameObject.AddComponent<UI_TitleScreen>(),
                ("_emailInput", email), ("_passwordInput", password), ("_confirmInput", confirm), ("_submitButton", submit), ("_submitText", submitText),
                ("_modeButton", mode), ("_modeText", modeText), ("_titleText", title), ("_messageText", message), ("_progress", progress.gameObject),
                ("_progressGauge", gauge), ("_serverText", server), ("_retryButton", retry), ("_fader", sceneFader));
            progress.gameObject.SetActive(false);
            EditorSceneManager.SaveScene(scene, TitlePath);
        }

        private static (TMP_InputField, RectTransform) Input(RectTransform parent, string name, float y, string placeholder, TMP_InputField.ContentType type)
        {
            RectTransform root = Kit.Box(name, parent, 60f, y, 520f, 96f);
            Image image = Kit.Picture(root, Kit.Ui("panel_card"), null, true, 1.4f);
            RectTransform area = Kit.Stretch("TextArea", root, 30f, 16f, 30f, 16f);
            area.gameObject.AddComponent<RectMask2D>();
            TextMeshProUGUI hint = Kit.Text(Kit.Stretch("Placeholder", area), placeholder, 30f, new Color32(170, 145, 120, 255), TextAlignmentOptions.Left);
            TextMeshProUGUI text = Kit.Text(Kit.Stretch("Text", area), string.Empty, 30f, Kit.Brown, TextAlignmentOptions.Left);
            hint.textWrappingMode = text.textWrappingMode = TextWrappingModes.NoWrap;
            var input = root.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = image;
            input.textViewport = area;
            input.textComponent = text;
            input.placeholder = hint;
            input.fontAsset = Kit.Font;
            input.pointSize = 30f;
            input.contentType = type;
            input.characterLimit = type == TMP_InputField.ContentType.Password ? 72 : 254;
            input.customCaretColor = true;
            input.caretColor = Kit.Brown;
            input.caretWidth = 3;
            input.selectionColor = new Color32(255, 200, 110, 160);
            return (input, root);
        }

        // ---------------------------------------------------------------- 농장 씬
        private static void BuildFarm()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera camera = CreateCamera();
            Transform managers = new GameObject("--- Manager ---").transform;
            Transform click = new GameObject("--- Click ---").transform;
            Transform game = new GameObject("--- Game ---").transform;
            Transform ui = new GameObject("--- UI ---").transform;

            // 저장과 재화처럼 다른 매니저가 기대는 것부터 놓는다
            Manager<CurrencyManager>(managers);
            Manager<BuildingManager>(managers);
            Manager<ResearchManager>(managers);
            Manager<AchievementManager>(managers);
            Manager<StoryManager>(managers);
            Manager<StatisticsManager>(managers);
            Manager<FeverManager>(managers);
            Manager<ProductionManager>(managers);
            Manager<DailyManager>(managers);
            Manager<SaveManager>(managers);

            Kit.Set(new GameObject("FarmClicker").AddComponent<FarmClicker>(), ("_camera", camera)).transform.SetParent(click, false);
            YuzuSpawner yuzu = BuildField(game);
            BuildFarmUi(ui, game, camera, yuzu);

            // 데이터가 준비될 때까지 모두 꺼 둔다
            foreach (Transform root in new[] { managers, click, game, ui })
            {
                root.gameObject.SetActive(false);
            }

            Kit.Set(
                new GameObject("FarmBootstrap").AddComponent<FarmBootstrap>(),
                ("_managerRoot", managers.gameObject), ("_sceneRoots", new Object[] { ui.gameObject, game.gameObject, click.gameObject }));
            EditorSceneManager.SaveScene(scene, FarmPath);
        }

        private static void Manager<T>(Transform parent) where T : MonoBehaviour
        {
            new GameObject(typeof(T).Name).AddComponent<T>().transform.SetParent(parent, false);
        }

        private static YuzuSpawner BuildField(Transform game)
        {
            // 배경 네 장을 겹쳐 두고 투명도로 바꾼다
            Transform scenery = new GameObject("Scenery").transform;
            scenery.SetParent(game, false);
            string[] themes = { "withered", "green", "winter", "golden" };
            var backgrounds = new SpriteRenderer[themes.Length];
            for (int i = 0; i < themes.Length; i++)
            {
                backgrounds[i] = Kit.Renderer($"Background_{themes[i]}", scenery, 0f, 0f, 1f, Background(themes[i]), -100 + i);
                backgrounds[i].color = new Color(1f, 1f, 1f, i == 0 ? 1f : 0f);
            }

            SpriteRenderer withered = Kit.Renderer("WitheredTree", scenery, -2.9f, -1.9f, 0.62f, Kit.Ingame("tree_withered"), 12);
            var snow = Instantiate($"{EffectRoot}/SnowParticle", scenery).GetComponent<ParticleSystem>();
            snow.transform.localPosition = new Vector3(0f, 6f, 0f);
            var sparkles = Instantiate($"{EffectRoot}/SparkleParticle", scenery).GetComponent<ParticleSystem>();

            // 건물 여덟 자리. 뒤에서 앞으로 놓는다
            Transform field = new GameObject("Field").transform;
            field.SetParent(game, false);
            (string Id, float X, float Y)[] spots =
            {
                ("airship", -3.35f, 2.05f), ("worldtree", 1.15f, 1.05f), ("greenhouse", -2.75f, 0.05f), ("juicer", 1.55f, -1.6f),
                ("tree", -2.95f, -1.85f), ("spa", -0.65f, -2.15f), ("train", 1.3f, -3.55f), ("duck", -3.05f, -3.6f),
            };
            var plots = new Object[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                GameObject plot = Instantiate($"Ingame/CitrusFarm/Plot_{spots[i].Id}", field);
                plot.transform.localPosition = new Vector3(spots[i].X, spots[i].Y, 0f);
                plot.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = spots[i].Id == "airship" ? -20 : 10 + i;
                plots[i] = plot.GetComponent<FarmPlot>();
            }

            plots[0].Let(airship => Kit.Set(((FarmPlot)airship).gameObject.AddComponent<FloatingMotion>(), ("_distance", new Vector2(0.25f, 0.12f))));
            var build = Instantiate($"{EffectRoot}/BuildParticle", field).GetComponent<ParticleSystem>();
            Kit.Set(field.gameObject.AddComponent<FarmField>(), ("_plots", plots), ("_buildParticle", build));

            // 누르는 카피바라
            GameObject farmer = CreateBather(game, -6.75f, -2.35f, 0.98f, out SpriteRenderer crown);
            farmer.name = "Farmer";
            var area = farmer.AddComponent<BoxCollider2D>();
            area.offset = new Vector2(0f, 0.75f);
            area.size = new Vector2(4.1f, 5.2f);
            farmer.AddComponent<FeedbackContainer>();
            farmer.AddComponent<Farmer>();
            farmer.AddComponent<SoundFeedback>();
            Kit.Set(farmer.AddComponent<FloaterFeedback>(), ("_prefab", Kit.Prefab("Ingame/CitrusFarm/Floater").GetComponent<Floater>()));
            Kit.Set(farmer.AddComponent<FruitFeedback>(), ("_particles", new Object[]
            {
                Instantiate($"{EffectRoot}/FruitParticle", farmer.transform).GetComponent<ParticleSystem>(),
                Instantiate($"{EffectRoot}/LeafParticle", farmer.transform).GetComponent<ParticleSystem>(),
            }));
            farmer.transform.Find("Visual").gameObject.AddComponent<ScaleFeedback>();
            Kit.Set(
                scenery.gameObject.AddComponent<FarmScenery>(),
                ("_backgrounds", backgrounds), ("_witheredTree", withered.gameObject), ("_crown", crown.gameObject), ("_snow", snow), ("_sparkles", sparkles));

            // 황금 유자
            var golden = new GameObject("GoldenYuzu");
            golden.transform.SetParent(game, false);
            var visual = new GameObject("Visual").transform;
            visual.SetParent(golden.transform, false);
            Kit.Renderer("Rays", visual, 0f, 0f, 0.55f, Kit.Ingame("rays"), 200).color = new Color(1f, 0.95f, 0.6f, 0.85f);
            Kit.Renderer("Yuzu", visual, 0f, 0f, 0.42f, Kit.Ingame("golden_yuzu"), 201);
            var circle = golden.AddComponent<CircleCollider2D>();
            circle.radius = 0.85f;
            GoldenYuzu goldenYuzu = Kit.Set(golden.AddComponent<GoldenYuzu>(), ("_collider", circle), ("_visual", visual));
            golden.SetActive(false);
            var spawner = new GameObject("YuzuSpawner").AddComponent<YuzuSpawner>();
            spawner.transform.SetParent(game, false);
            var catchParticle = Instantiate($"{EffectRoot}/YuzuParticle", spawner.transform).GetComponent<ParticleSystem>();
            Kit.Set(spawner, ("_yuzu", goldenYuzu), ("_catchParticle", catchParticle));
            return spawner;
        }

        private static GameObject CreateBather(Transform parent, float x, float y, float scale, out SpriteRenderer crown)
        {
            // 욕조 뒤에 카피바라를 두어 몸이 물에 잠긴 것처럼 보이게 한다
            var root = new GameObject("Bather");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, 0f);
            root.transform.localScale = Vector3.one * scale;
            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);
            visual.localPosition = new Vector3(0f, -1.6f, 0f);
            SpriteRenderer body = Kit.Renderer("Capybara", visual, 0f, 3.2f, 1.08f, null, 100);
            body.gameObject.AddComponent<Animator>().runtimeAnimatorController = Kit.Load<RuntimeAnimatorController>("Assets/04_Animation/Capybara.controller");
            body.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/03_Sprite/Ingame/Ingame_capybara_idle_spritesheet.png").OfType<Sprite>().First();
            Kit.Renderer("Tangerine", body.transform, 0.44f, 1.2f, 0.3f, Kit.Ui("icon_tangerine"), 101);
            crown = Kit.Renderer("Crown", body.transform, 0.45f, 1.42f, 0.6f, Kit.Ingame("crown"), 102);
            crown.gameObject.SetActive(false);
            Kit.Renderer("Tub", visual, 0f, 1.55f, 0.8f, Kit.Ingame("tub"), 110);
            return root;
        }

        // ---------------------------------------------------------------- 농장 화면
        private static void BuildFarmUi(Transform ui, Transform game, Camera camera, YuzuSpawner yuzu)
        {
            CreateEventSystem(ui);
            RectTransform hud = CreateCanvas("HudCanvas", ui, camera, 600);
            RectTransform shop = CreateCanvas("ShopCanvas", ui, camera, 610);
            RectTransform popups = CreateCanvas("PopupCanvas", ui, camera, 1000);
            UI_SceneFader fader = CreateFader(CreateCanvas("FaderCanvas", ui, camera, 2000));

            UI_Toast toast = BuildToast(CreateCanvas("ToastCanvas", ui, camera, 1200));
            UI_MessagePopup message = MessagePopup(popups);
            UI_RebirthPopup rebirth = RebirthPopup(popups, toast);
            BuildHud(hud, message, fader);
            BuildShop(shop);

            // 메뉴 버튼과 팝업
            UI_SideMenu menu = BuildMenu(hud);
            Kit.Set(
                menu,
                ("_attendancePopup", AttendancePopup(popups)), ("_roulettePopup", RoulettePopup(popups)), ("_achievementPopup", AchievementPopup(popups)),
                ("_noticePopup", NoticePopup(popups)), ("_rebirthPopup", rebirth), ("_settingsPopup", SettingsPopup(popups, message, fader)));

            // 이야기와 소식
            UI_StoryPopup story = StoryPopup(popups);
            UI_EndingPopup ending = EndingPopup(popups, rebirth, game);
            Kit.Set(
                popups.gameObject.AddComponent<UI_StoryDirector>(),
                ("_storyTable", Kit.Data<StoryTableSO>("StoryTable")), ("_storyPopup", story), ("_endingPopup", ending));
            Kit.Set(
                toast.gameObject.AddComponent<UI_FarmNews>(),
                ("_toast", toast), ("_yuzuSpawner", yuzu), ("_art", Kit.Data<FarmArtSO>("FarmArt")), ("_trophySprite", Kit.Ui("icon_trophy")),
                ("_yuzuSprite", Kit.Ingame("golden_yuzu")), ("_snowSprite", Kit.Ui("icon_snow")), ("_cloudSprite", Kit.Ui("icon_cloud_off")));
            var opening = new GameObject("FarmOpening").AddComponent<FarmOpening>();
            opening.transform.SetParent(game, false);
            Kit.Set(opening, ("_offlinePopup", OfflinePopup(popups)));
        }

        private static void BuildHud(RectTransform hud, UI_MessagePopup message, UI_SceneFader fader)
        {
            // 왼쪽 위: 이야기의 목표
            RectTransform goal = Kit.Anchor(Kit.Box("GoalTracker", hud, 18f, 16f, 410f, 142f), 0f, 1f);
            Kit.Picture(goal, Kit.Ui("panel_cream"), null, true, 1.5f);
            TextMeshProUGUI chapter = Kit.Text(Kit.Box("ChapterText", goal, 24f, 12f, 362f, 32f), "1장", 23f, Kit.Orange, TextAlignmentOptions.Left).Fit(14f);
            TextMeshProUGUI goalText = Kit.Text(Kit.Box("GoalText", goal, 24f, 44f, 362f, 34f), "목표", 22f, Kit.Brown, TextAlignmentOptions.Left).Fit(14f);
            RectTransform bar = Kit.Box("Gauge", goal, 24f, 86f, 362f, 38f);
            UI_Gauge gauge = Kit.Gauge(bar, new Color32(255, 159, 46, 255), 2.2f);
            TextMeshProUGUI current = Kit.Text(Kit.Box("CurrentText", bar, 6f, 2f, 170f, 34f), "0", 20f, Color.white, TextAlignmentOptions.Right, true).Fit(12f);
            TextMeshProUGUI target = Kit.Text(Kit.Box("TargetText", bar, 180f, 2f, 176f, 34f), "/ 0", 20f, Color.white, TextAlignmentOptions.Left, true).Fit(12f);
            Kit.Set(
                goal.gameObject.AddComponent<UI_GoalTracker>(),
                ("_storyTable", Kit.Data<StoryTableSO>("StoryTable")), ("_chapterText", chapter), ("_goalText", goalText), ("_gauge", gauge),
                ("_currentText", Kit.Number(current)), ("_targetText", Kit.Number(target, "/ ")));

            // 가운데 위: 가진 귤. 자주 바뀌므로 따로 묶어 다른 화면까지 다시 그리지 않게 한다
            RectTransform counter = Kit.Anchor(Kit.Box("CurrencyHud", hud, 446f, 12f, 420f, 146f), 0.5f, 1f);
            counter.gameObject.AddComponent<Canvas>();
            Kit.Picture(Kit.Stretch("Background", counter), Kit.Ui("panel_dark"), null, false, 1.3f);
            Kit.Picture(Kit.Box("Icon", counter, 18f, 20f, 76f, 76f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI tangerine = Kit.Text(Kit.Box("TangerineText", counter, 100f, 16f, 302f, 80f), "0", 58f, Color.white, TextAlignmentOptions.Center, true).Fit(24f);
            TextMeshProUGUI perSecond = Kit.Text(Kit.Box("PerSecondText", counter, 20f, 98f, 380f, 34f), "초당 0", 25f, new Color32(255, 222, 150, 255)).Fit(14f);
            RectTransform seed = Kit.Anchor(Kit.Box("Seed", hud, 884f, 16f, 200f, 64f), 0.5f, 1f);
            Kit.Picture(seed, Kit.Ui("panel_dark"), null, false, 1.8f);
            Kit.Picture(Kit.Box("Icon", seed, 10f, 6f, 52f, 52f), Kit.Ui("icon_seed"));
            TextMeshProUGUI seedText = Kit.Text(Kit.Box("SeedText", seed, 66f, 10f, 122f, 44f), "0", 30f, new Color32(255, 226, 120, 255), TextAlignmentOptions.Left).Fit(14f);
            Kit.Set(
                counter.gameObject.AddComponent<UI_CurrencyHud>(),
                ("_tangerineText", Kit.Number(tangerine)), ("_perSecondText", Kit.Number(perSecond, "초당 ", "", true)), ("_seedRoot", seed.gameObject), ("_seedText", Kit.Number(seedText)));

            // 상점 바로 왼쪽: 저장 상태
            RectTransform save = Kit.Anchor(Kit.Box("SaveIndicator", hud, 1212f, 16f, 64f, 64f), 1f, 1f);
            Image saveIcon = Kit.Picture(save, Kit.Ui("icon_cloud_ok"));
            Kit.Set(
                save.gameObject.AddComponent<UI_SaveIndicator>(),
                ("_icon", saveIcon), ("_savedSprite", Kit.Ui("icon_cloud_ok")), ("_savingSprite", Kit.Ui("icon_cloud_sync")), ("_offlineSprite", Kit.Ui("icon_cloud_off")),
                ("_messagePopup", message), ("_fader", fader));

            // 피버 게이지 둘과 한파 띠
            FeverGauge(hud, FeverKind.Harvest, 436f, "icon_storm", new Color32(255, 176, 48, 255));
            FeverGauge(hud, FeverKind.Hand, 664f, "icon_hand", new Color32(255, 120, 90, 255));
            RectTransform cold = Kit.Anchor(Kit.Box("ColdBanner", hud, 18f, 168f, 410f, 112f), 0f, 1f);
            RectTransform coldRoot = Kit.Stretch("Root", cold);
            Kit.Picture(coldRoot, Kit.Ui("panel_icon"), null, false, 1.4f);
            Kit.Picture(Kit.Box("Icon", coldRoot, 14f, 20f, 72f, 72f), Kit.Ui("icon_snow"));
            Kit.Text(Kit.Box("TitleText", coldRoot, 92f, 12f, 304f, 36f), "한파! 카피바라를 눌러 마을을 데워요", 24f, new Color32(40, 84, 140, 255)).Fit(14f);
            RectTransform coldBar = Kit.Box("Gauge", coldRoot, 94f, 54f, 298f, 40f);
            UI_Gauge coldGauge = Kit.Gauge(coldBar, new Color32(255, 130, 70, 255), 2f);
            TextMeshProUGUI coldCount = Kit.Text(Kit.Stretch("CountText", coldBar), "120번 남음", 23f, Color.white, TextAlignmentOptions.Center, true).Fit(13f);
            Kit.Set(cold.gameObject.AddComponent<UI_ColdBanner>(), ("_root", coldRoot), ("_gauge", coldGauge), ("_countText", coldCount));
        }

        private static void FeverGauge(RectTransform hud, FeverKind kind, float x, string icon, Color color)
        {
            RectTransform holder = Kit.Anchor(Kit.Box($"FeverGauge_{kind}", hud, x, 170f, 212f, 66f), 0.5f, 1f);
            RectTransform root = Kit.Stretch("Root", holder);
            Kit.Picture(root, Kit.Ui("panel_cream"), null, false, 1.8f);
            Kit.Picture(Kit.Box("Icon", root, 6f, 7f, 52f, 52f), Kit.Ui(icon));
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", root, 60f, 7f, 142f, 26f), "대풍년", 19f, Kit.Brown).Fit(11f);
            RectTransform bar = Kit.Box("Gauge", root, 60f, 34f, 140f, 24f);
            UI_Gauge gauge = Kit.Gauge(bar, color, 3.2f);
            TextMeshProUGUI seconds = Kit.Text(Kit.Stretch("SecondsText", bar), "0초", 16f, Color.white, TextAlignmentOptions.Center, true).Fit(10f);
            Kit.Set(holder.gameObject.AddComponent<UI_FeverGauge>(), ("_kind", kind), ("_root", root.gameObject), ("_gauge", gauge), ("_titleText", title), ("_secondsText", seconds));
        }

        private static UI_SideMenu BuildMenu(RectTransform hud)
        {
            // 아래쪽에 버튼을 한 줄로 놓는다
            RectTransform bar = Kit.Anchor(Kit.Box("SideMenu", hud, 18f, 952f, 760f, 118f), 0f, 0f);
            var layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 14f;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childAlignment = TextAnchor.MiddleLeft;
            (Button attendance, GameObject attendanceDot) = MenuButton(bar, "Attendance", "icon_calendar", "출석");
            (Button roulette, GameObject rouletteDot) = MenuButton(bar, "Roulette", "icon_roulette", "룰렛");
            (Button achievement, _) = MenuButton(bar, "Achievement", "icon_trophy", "업적");
            (Button notice, GameObject noticeDot) = MenuButton(bar, "Notice", "icon_notice", "공지");
            (Button settings, _) = MenuButton(bar, "Settings", "icon_gear", "설정");
            (Button rebirth, _) = MenuButton(bar, "Rebirth", "icon_seed", "새 농장");
            return Kit.Set(
                bar.gameObject.AddComponent<UI_SideMenu>(),
                ("_attendanceButton", attendance), ("_rouletteButton", roulette), ("_achievementButton", achievement), ("_noticeButton", notice),
                ("_rebirthButton", rebirth), ("_settingsButton", settings), ("_attendanceDot", attendanceDot), ("_rouletteDot", rouletteDot), ("_noticeDot", noticeDot));
        }

        private static (Button, GameObject) MenuButton(RectTransform parent, string name, string icon, string label)
        {
            RectTransform root = Kit.Box($"{name}Button", parent, 0f, 0f, 104f, 108f);
            Button button = Kit.Button(root, Kit.Ui("round_cream"));
            Kit.Picture(Kit.Box("Icon", root, 25f, 12f, 54f, 54f), Kit.Ui(icon));
            Kit.Text(Kit.Box("LabelText", root, -2f, 66f, 108f, 32f), label, 24f, Color.white, TextAlignmentOptions.Center, true).Fit(14f);
            RectTransform dot = Kit.Box("RedDot", root, 74f, 0f, 32f, 32f);
            Kit.Picture(dot, Kit.Ui("reddot"));
            dot.gameObject.SetActive(false);
            return (button, dot.gameObject);
        }

        private static UI_Toast BuildToast(RectTransform canvas)
        {
            // 메뉴 바로 위에 잠깐 떠오르는 알림
            RectTransform holder = Kit.Anchor(Kit.Box("Toast", canvas, 360f, 822f, 590f, 112f), 0.5f, 0f);
            RectTransform panel = Kit.Stretch("Panel", holder);
            var group = panel.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            Kit.Picture(panel, Kit.Ui("panel_gold"), null, false, 1.4f);
            Image icon = Kit.Picture(Kit.Box("Icon", panel, 22f, 18f, 76f, 76f), Kit.Ui("icon_trophy"));
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", panel, 112f, 16f, 456f, 42f), "소식", 29f, Kit.Brown, TextAlignmentOptions.Left).Fit(16f);
            TextMeshProUGUI body = Kit.Text(Kit.Box("BodyText", panel, 112f, 58f, 456f, 36f), "내용", 21f, Kit.Soft, TextAlignmentOptions.Left).Fit(12f);
            return Kit.Set(holder.gameObject.AddComponent<UI_Toast>(), ("_panel", panel), ("_canvasGroup", group), ("_icon", icon), ("_titleText", title), ("_bodyText", body));
        }

        private static void BuildShop(RectTransform canvas)
        {
            // 오른쪽 끝에 붙어 위아래로 늘어난다
            RectTransform shop = Kit.Box("Shop", canvas, 0f, 0f, 0f, 0f);
            shop.anchorMin = new Vector2(1f, 0f);
            shop.anchorMax = new Vector2(1f, 1f);
            shop.pivot = new Vector2(1f, 0.5f);
            shop.sizeDelta = new Vector2(ShopWidth, 0f);
            shop.anchoredPosition = Vector2.zero;
            Kit.Picture(shop, Kit.Ui("panel_wood"), null, true, 0.9f);
            (Button building, _) = Kit.TextButton("BuildingTab", shop, 28f, 22f, 280f, 82f, "건물", "button_orange", 34f);
            (Button research, _) = Kit.TextButton("ResearchTab", shop, 322f, 22f, 280f, 82f, "연구", "button_gray", 34f);
            RectTransform dot = Kit.Box("RedDot", (RectTransform)research.transform, 250f, -6f, 36f, 36f);
            Kit.Picture(dot, Kit.Ui("reddot"));

            // 건물 목록과 한 번에 살 수
            RectTransform buildings = Kit.Stretch("BuildingList", shop, 28f, 112f, 28f, 26f);
            Kit.Text(Kit.Box("AmountLabel", buildings, 0f, 4f, 150f, 52f), "한 번에", 26f, Color.white, TextAlignmentOptions.Center, true);
            string[] labels = { "1개", "10개", "최대" };
            var buttons = new Object[labels.Length];
            var images = new Object[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                (Button button, _) = Kit.TextButton($"AmountButton{i + 1}", buildings, 158f + i * 139f, 2f, 130f, 58f, labels[i], i == 0 ? "button_green" : "button_gray", 25f);
                buttons[i] = button;
                images[i] = button.GetComponent<Image>();
            }

            RectTransform buildingContent = Kit.Scroll(Kit.Stretch("Scroll", buildings, 0f, 68f, 0f, 0f), 6f);
            Kit.Set(
                buildings.gameObject.AddComponent<UI_BuildingList>(),
                ("_itemPrefab", Kit.Prefab("UI/CitrusFarm/UI_BuildingItem").GetComponent<UI_BuildingItem>()), ("_content", buildingContent), ("_art", Kit.Data<FarmArtSO>("FarmArt")),
                ("_amountButtons", buttons), ("_amountImages", images), ("_selectedSprite", Kit.Ui("button_green")), ("_normalSprite", Kit.Ui("button_gray")));

            // 연구 목록
            RectTransform researches = Kit.Stretch("ResearchList", shop, 28f, 112f, 28f, 26f);
            RectTransform researchContent = Kit.Scroll(Kit.Stretch("Scroll", researches), 6f);
            Kit.Set(
                researches.gameObject.AddComponent<UI_ResearchList>(),
                ("_itemPrefab", Kit.Prefab("UI/CitrusFarm/UI_ResearchItem").GetComponent<UI_ResearchItem>()), ("_content", researchContent), ("_art", Kit.Data<FarmArtSO>("FarmArt")));
            researches.gameObject.SetActive(false);
            Kit.Set(
                shop.gameObject.AddComponent<UI_Shop>(),
                ("_buildingTab", building), ("_researchTab", research), ("_buildingTabImage", building.GetComponent<Image>()), ("_researchTabImage", research.GetComponent<Image>()),
                ("_selectedSprite", Kit.Ui("button_orange")), ("_normalSprite", Kit.Ui("button_gray")), ("_buildingList", buildings.GetComponent<UI_BuildingList>()),
                ("_researchList", researches.GetComponent<UI_ResearchList>()), ("_researchDot", dot.gameObject));
        }

        // ---------------------------------------------------------------- 팝업
        private static (T Popup, RectTransform Panel) Popup<T>(RectTransform canvas, float width, float height, string title, bool closable = true) where T : UI_Popup
        {
            // 뒤를 어둡게 가리고 가운데에 액자를 놓는다
            RectTransform root = Kit.Stretch(typeof(T).Name, canvas);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            Kit.Picture(root, null, new Color(0.12f, 0.07f, 0.04f, 0.62f), true);
            RectTransform panel = Kit.Anchor(Kit.Box("Panel", root, 960f - width / 2f, 540f - height / 2f, width, height), 0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            Kit.Picture(panel, Kit.Ui("popup_frame"), null, true);
            if (title != null)
            {
                Ribbon(panel, width, title);
            }

            var closeButtons = new Object[closable ? 1 : 0];
            if (closable)
            {
                RectTransform close = Kit.Box("CloseButton", panel, width - 72f, -22f, 92f, 92f);
                closeButtons[0] = Kit.Button(close, Kit.Ui("round_red"), false);
                Kit.Picture(Kit.Box("Icon", close, 23f, 19f, 46f, 46f), Kit.Ui("icon_close"));
            }

            T popup = root.gameObject.AddComponent<T>();
            Kit.Set(popup, ("_canvasGroup", group), ("_panel", panel), ("_closeButtons", closeButtons));
            root.gameObject.SetActive(false);
            return (popup, panel);
        }

        private static TextMeshProUGUI Ribbon(RectTransform panel, float width, string title)
        {
            RectTransform ribbon = Kit.Box("Ribbon", panel, width / 2f - 280f, -40f, 560f, 122f);
            Kit.Picture(ribbon, Kit.Ui("ribbon"));
            return Kit.Text(Kit.Box("TitleText", ribbon, 90f, 14f, 380f, 72f), title, 42f, Color.white, TextAlignmentOptions.Center, true).Fit(20f);
        }

        private static UI_AttendancePopup AttendancePopup(RectTransform canvas)
        {
            (UI_AttendancePopup popup, RectTransform panel) = Popup<UI_AttendancePopup>(canvas, 1160f, 640f, "출석 보상");
            Kit.Text(Kit.Box("GuideText", panel, 60f, 92f, 1040f, 40f), "날마다 농장에 들러 보상을 받으세요. 한국 시간 자정에 새 칸이 열려요.", 24f, Kit.Soft).Fit(14f);
            var slots = new Object[7];
            for (int i = 0; i < slots.Length; i++)
            {
                RectTransform slot = Kit.Box($"Slot{i + 1}", panel, 50f + i * 152f, 150f, 144f, 250f);
                Image background = Kit.Picture(slot, Kit.Ui("panel_card"), null, false, 1.5f);
                TextMeshProUGUI day = Kit.Text(Kit.Box("DayText", slot, 10f, 14f, 124f, 38f), $"{i + 1}일", 28f, Kit.Brown).Fit(14f);
                Image icon = Kit.Picture(Kit.Box("Icon", slot, 27f, 62f, 90f, 90f), Kit.Ui("icon_tangerine"));
                TextMeshProUGUI reward = Kit.Text(Kit.Box("RewardText", slot, 8f, 164f, 128f, 66f), "보상", 21f, Kit.Orange);
                RectTransform stamp = Kit.Box("Stamp", slot, 22f, 72f, 100f, 100f);
                Kit.Picture(stamp, Kit.Ui("icon_check"));
                slots[i] = Kit.Set(
                    slot.gameObject.AddComponent<UI_AttendanceSlot>(),
                    ("_background", background), ("_normalSprite", Kit.Ui("panel_card")), ("_todaySprite", Kit.Ui("panel_gold")), ("_stampedSprite", Kit.Ui("panel_green")),
                    ("_dayText", day), ("_icon", icon), ("_rewardText", reward), ("_stamp", stamp));
            }

            TextMeshProUGUI message = Kit.Text(Kit.Box("MessageText", panel, 60f, 414f, 1040f, 44f), string.Empty, 27f, Kit.Orange).Fit(15f);
            (Button claim, TextMeshProUGUI claimText) = Kit.TextButton("ClaimButton", panel, 360f, 470f, 440f, 108f, "오늘 보상 받기", "button_orange", 38f);
            return Kit.Set(popup, ("_slots", slots), ("_claimButton", claim), ("_claimText", claimText), ("_messageText", message), ("_art", Kit.Data<FarmArtSO>("FarmArt")));
        }

        private static UI_RoulettePopup RoulettePopup(RectTransform canvas)
        {
            (UI_RoulettePopup popup, RectTransform panel) = Popup<UI_RoulettePopup>(canvas, 780f, 940f, "행운의 귤 룰렛");
            RectTransform wheel = Kit.Box("Wheel", panel, 100f, 124f, 580f, 580f);
            Kit.Picture(wheel, Kit.Ui("wheel"));
            var slots = new Object[6];
            for (int i = 0; i < slots.Length; i++)
            {
                // 칸마다 가운데를 축으로 돌려 놓으면 글자도 판과 함께 돈다
                RectTransform slot = Kit.Box($"Slot{i + 1}", wheel, 0f, 0f, 580f, 580f);
                slot.localEulerAngles = new Vector3(0f, 0f, -60f * i);
                Image icon = Kit.Picture(Kit.Box("Icon", slot, 252f, 58f, 76f, 76f), Kit.Ui("icon_tangerine"));
                TextMeshProUGUI label = Kit.Text(Kit.Box("LabelText", slot, 200f, 138f, 180f, 40f), "보상", 27f, Color.white, TextAlignmentOptions.Center, true).Fit(14f);
                slots[i] = Kit.Set(slot.gameObject.AddComponent<UI_RouletteSlot>(), ("_icon", icon), ("_labelText", label));
            }

            RectTransform pin = Kit.Box("Pin", panel, 350f, 84f, 80f, 90f);
            pin.pivot = new Vector2(0.5f, 0.85f);
            pin.anchoredPosition += new Vector2(0f, 90f * 0.35f);
            Kit.Picture(pin, Kit.Ui("wheel_pin"));
            TextMeshProUGUI message = Kit.Text(Kit.Box("MessageText", panel, 60f, 720f, 660f, 56f), string.Empty, 32f, Kit.Orange).Fit(16f);
            (Button spin, TextMeshProUGUI spinText) = Kit.TextButton("SpinButton", panel, 170f, 784f, 440f, 108f, "돌리기", "button_orange", 38f);
            return Kit.Set(
                popup,
                ("_wheel", wheel), ("_pin", pin), ("_slots", slots), ("_spinButton", spin), ("_spinText", spinText), ("_messageText", message), ("_art", Kit.Data<FarmArtSO>("FarmArt")));
        }

        private static UI_AchievementPopup AchievementPopup(RectTransform canvas)
        {
            (UI_AchievementPopup popup, RectTransform panel) = Popup<UI_AchievementPopup>(canvas, 1140f, 880f, "농장의 업적");
            TextMeshProUGUI summary = Kit.Text(Kit.Box("SummaryText", panel, 60f, 92f, 1020f, 44f), string.Empty, 28f, Kit.Brown).Fit(16f);
            RectTransform content = Kit.Scroll(Kit.Box("Scroll", panel, 48f, 146f, 1044f, 686f), 12f, 2, new Vector2(508f, 128f));
            return Kit.Set(popup, ("_itemPrefab", Kit.Prefab("UI/CitrusFarm/UI_AchievementItem").GetComponent<UI_AchievementItem>()), ("_content", content), ("_summaryText", summary));
        }

        private static UI_NoticePopup NoticePopup(RectTransform canvas)
        {
            (UI_NoticePopup popup, RectTransform panel) = Popup<UI_NoticePopup>(canvas, 1240f, 800f, "마을 소식");
            RectTransform content = Kit.Scroll(Kit.Box("Scroll", panel, 44f, 104f, 430f, 650f), 10f);
            RectTransform detail = Kit.Box("Detail", panel, 492f, 108f, 704f, 642f);
            Kit.Picture(detail, Kit.Ui("panel_card"), null, false, 1.3f);
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", detail, 36f, 28f, 632f, 52f), string.Empty, 33f, Kit.Brown, TextAlignmentOptions.Left).Fit(18f);
            TextMeshProUGUI date = Kit.Text(Kit.Box("DateText", detail, 36f, 82f, 632f, 34f), string.Empty, 21f, Kit.Orange, TextAlignmentOptions.Left).Fit(13f);
            Kit.Picture(Kit.Box("Line", detail, 36f, 126f, 632f, 4f), null, new Color32(240, 207, 154, 255));

            // 긴 공지는 내용만 위아래로 넘긴다
            RectTransform bodyContent = Kit.Scroll(Kit.Box("BodyScroll", detail, 32f, 142f, 640f, 474f), 0f);
            bodyContent.GetComponent<VerticalLayoutGroup>().childControlHeight = true;
            TextMeshProUGUI body = Kit.Text(Kit.Box("BodyText", bodyContent, 0f, 0f, 632f, 100f), string.Empty, 26f, Kit.Brown, TextAlignmentOptions.TopLeft);
            body.lineSpacing = 14f;
            return Kit.Set(
                popup,
                ("_itemPrefab", Kit.Prefab("UI/CitrusFarm/UI_NoticeItem").GetComponent<UI_NoticeItem>()), ("_content", content),
                ("_detailTitleText", title), ("_detailDateText", date), ("_detailBodyText", body));
        }

        private static UI_RebirthPopup RebirthPopup(RectTransform canvas, UI_Toast toast)
        {
            (UI_RebirthPopup popup, RectTransform panel) = Popup<UI_RebirthPopup>(canvas, 860f, 800f, "새 농장으로");
            Kit.Picture(Kit.Box("Glow", panel, 310f, 72f, 240f, 240f), Kit.Ingame("glow"), new Color(1f, 0.9f, 0.4f, 0.9f));
            Kit.Picture(Kit.Box("Icon", panel, 350f, 112f, 160f, 160f), Kit.Ui("icon_seed"));
            TextMeshProUGUI seed = Kit.Text(Kit.Box("SeedText", panel, 60f, 282f, 740f, 60f), "황금 씨앗 +0개", 44f, Kit.Orange).Fit(20f);
            TextMeshProUGUI multiplier = Kit.Text(Kit.Box("MultiplierText", panel, 60f, 344f, 740f, 46f), "생산 보너스", 30f, Kit.Green).Fit(16f);
            RectTransform rule = Kit.Box("Rule", panel, 60f, 402f, 740f, 168f);
            Kit.Picture(rule, Kit.Ui("panel_card"), null, false, 1.4f);
            Kit.Text(Kit.Box("KeepText", rule, 26f, 16f, 688f, 40f), "남는 것: 황금 씨앗, 업적, 최고 기록", 25f, Kit.Green, TextAlignmentOptions.Left).Fit(15f);
            Kit.Text(Kit.Box("ResetText", rule, 26f, 58f, 688f, 40f), "처음부터: 귤, 건물, 연구, 이야기", 25f, new Color32(196, 74, 58, 255), TextAlignmentOptions.Left).Fit(15f);
            TextMeshProUGUI next = Kit.Text(Kit.Box("NextText", rule, 26f, 108f, 688f, 40f), string.Empty, 21f, Kit.Soft, TextAlignmentOptions.Left).Fit(13f);
            (Button button, TextMeshProUGUI buttonText) = Kit.TextButton("RebirthButton", panel, 190f, 610f, 480f, 112f, "새 농장 시작하기", "button_orange", 38f);
            return Kit.Set(
                popup,
                ("_seedText", seed), ("_multiplierText", multiplier), ("_nextText", next), ("_rebirthButton", button), ("_buttonText", buttonText),
                ("_toast", toast), ("_seedSprite", Kit.Ui("icon_seed")));
        }

        private static UI_SettingsPopup SettingsPopup(RectTransform canvas, UI_MessagePopup message, UI_SceneFader fader)
        {
            (UI_SettingsPopup popup, RectTransform panel) = Popup<UI_SettingsPopup>(canvas, 780f, 700f, "설정");
            Slider music = VolumeSlider(panel, "MusicSlider", 126f, "icon_music", "음악");
            Slider sound = VolumeSlider(panel, "SoundSlider", 226f, "icon_sound", "효과음");
            RectTransform account = Kit.Box("Account", panel, 60f, 334f, 660f, 96f);
            Kit.Picture(account, Kit.Ui("panel_card"), null, false, 1.5f);
            Kit.Text(Kit.Box("LabelText", account, 24f, 12f, 612f, 30f), "로그인한 계정", 20f, Kit.Soft, TextAlignmentOptions.Left);
            TextMeshProUGUI email = Kit.Text(Kit.Box("AccountText", account, 24f, 42f, 612f, 42f), string.Empty, 27f, Kit.Brown, TextAlignmentOptions.Left).Fit(13f);
            (Button save, TextMeshProUGUI saveText) = Kit.TextButton("SaveButton", panel, 60f, 466f, 320f, 100f, "지금 저장", "button_green", 32f);
            (Button logOut, _) = Kit.TextButton("LogOutButton", panel, 400f, 466f, 320f, 100f, "로그아웃", "button_red", 32f);
            Kit.Text(Kit.Box("GuideText", panel, 60f, 586f, 660f, 56f), "농장은 15초마다, 중요한 일이 있을 때마다 서버에 저장돼요.", 21f, Kit.Soft).Fit(13f);
            return Kit.Set(
                popup,
                ("_musicSlider", music), ("_soundSlider", sound), ("_accountText", email), ("_saveButton", save), ("_saveText", saveText), ("_logOutButton", logOut),
                ("_messagePopup", message), ("_fader", fader));
        }

        private static Slider VolumeSlider(RectTransform panel, string name, float y, string icon, string label)
        {
            Kit.Picture(Kit.Box($"{name}Icon", panel, 60f, y, 64f, 64f), Kit.Ui(icon));
            Kit.Text(Kit.Box($"{name}Label", panel, 134f, y + 8f, 120f, 48f), label, 29f, Kit.Brown, TextAlignmentOptions.Left).Fit(16f);
            RectTransform root = Kit.Box(name, panel, 272f, y + 10f, 440f, 44f);
            RectTransform track = Kit.Stretch("Track", root, 0f, 10f, 0f, 10f);
            Kit.Picture(track, Kit.Ui("panel_white"), new Color32(120, 92, 72, 255), true, 2.4f);
            RectTransform fillArea = Kit.Stretch("FillArea", root, 4f, 14f, 4f, 14f);
            RectTransform fill = Kit.Stretch("Fill", fillArea);
            Kit.Picture(fill, Kit.Ui("panel_white"), new Color32(255, 159, 46, 255), false, 2.8f);
            RectTransform handleArea = Kit.Stretch("HandleArea", root, 22f, 0f, 22f, 0f);
            RectTransform handle = Kit.Box("Handle", handleArea, 0f, 0f, 56f, 0f);
            Image knob = Kit.Picture(handle, Kit.Ui("icon_tangerine"), null, true);
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            handle.sizeDelta = new Vector2(56f, 14f);
            slider.value = 0.7f;
            return slider;
        }

        private static UI_OfflinePopup OfflinePopup(RectTransform canvas)
        {
            (UI_OfflinePopup popup, RectTransform panel) = Popup<UI_OfflinePopup>(canvas, 780f, 620f, "다시 만나 반가워요");
            TextMeshProUGUI time = Kit.Text(Kit.Box("TimeText", panel, 60f, 104f, 660f, 44f), string.Empty, 27f, Kit.Brown).Fit(15f);
            Kit.Picture(Kit.Box("Glow", panel, 280f, 148f, 220f, 220f), Kit.Ingame("glow"), new Color(1f, 0.8f, 0.35f, 0.8f));
            Kit.Picture(Kit.Box("Icon", panel, 325f, 172f, 130f, 130f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI reward = Kit.Text(Kit.Box("RewardText", panel, 60f, 308f, 660f, 76f), "+0", 56f, Color.white, TextAlignmentOptions.Center, true).Fit(24f);
            TextMeshProUGUI rule = Kit.Text(Kit.Box("RuleText", panel, 60f, 388f, 660f, 40f), string.Empty, 21f, Kit.Soft).Fit(13f);
            (Button confirm, _) = Kit.TextButton("ConfirmButton", panel, 210f, 446f, 360f, 108f, "고마워, 오리들!", "button_orange", 34f);
            var existing = (Button)new SerializedObject(popup).FindProperty("_closeButtons").GetArrayElementAtIndex(0).objectReferenceValue;
            return Kit.Set(popup, ("_timeText", time), ("_rewardText", Kit.Number(reward, "+")), ("_ruleText", rule), ("_closeButtons", new Object[] { existing, confirm }));
        }

        private static UI_MessagePopup MessagePopup(RectTransform canvas)
        {
            (UI_MessagePopup popup, RectTransform panel) = Popup<UI_MessagePopup>(canvas, 780f, 460f, null, false);
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", panel, 50f, 44f, 680f, 60f), "안내", 40f, Kit.Brown).Fit(20f);
            TextMeshProUGUI body = Kit.Text(Kit.Box("BodyText", panel, 60f, 114f, 660f, 160f), string.Empty, 26f, Kit.Soft);
            RectTransform buttons = Kit.Box("Buttons", panel, 60f, 292f, 660f, 104f);
            var layout = buttons.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            (Button cancel, _) = Kit.TextButton("CancelButton", buttons, 0f, 0f, 300f, 100f, "취소", "button_gray", 32f);
            (Button confirm, TextMeshProUGUI confirmText) = Kit.TextButton("ConfirmButton", buttons, 0f, 0f, 320f, 100f, "확인", "button_orange", 32f);
            return Kit.Set(popup, ("_titleText", title), ("_bodyText", body), ("_confirmButton", confirm), ("_confirmText", confirmText), ("_cancelButton", cancel));
        }

        private static UI_StoryPopup StoryPopup(RectTransform canvas)
        {
            (UI_StoryPopup popup, RectTransform panel) = Popup<UI_StoryPopup>(canvas, 1240f, 900f, null, false);
            RectTransform frame = Kit.Box("Picture", panel, 60f, 52f, 1120f, 560f);
            frame.gameObject.AddComponent<RectMask2D>();
            Image picture = Kit.Picture(Kit.Stretch("Illustration", frame), Kit.Load<Sprite>("Assets/03_Sprite/CitrusFarm/Story/story_1_withered.png"));
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", panel, 60f, 624f, 1120f, 56f), "이야기", 38f, Kit.Orange).Fit(20f);
            TextMeshProUGUI line = Kit.Text(Kit.Box("LineText", panel, 80f, 682f, 1080f, 116f), string.Empty, 35f, Kit.Brown);
            line.lineSpacing = 8f;
            TextMeshProUGUI next = Kit.Text(Kit.Box("NextText", panel, 60f, 806f, 1120f, 40f), "눌러서 계속", 23f, Kit.Soft).Fit(14f);

            // 화면 어디를 눌러도 다음 줄로 넘어간다
            RectTransform touch = Kit.Stretch("NextButton", popup.transform);
            Kit.Picture(touch, null, new Color(1f, 1f, 1f, 0f), true);
            var button = touch.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            return Kit.Set(popup, ("_illustration", picture), ("_titleText", title), ("_lineText", line), ("_nextButton", button), ("_nextText", next));
        }

        private static UI_EndingPopup EndingPopup(RectTransform canvas, UI_RebirthPopup rebirth, Transform game)
        {
            (UI_EndingPopup popup, RectTransform panel) = Popup<UI_EndingPopup>(canvas, 1000f, 860f, "귤 왕국 완성!");
            Kit.Text(Kit.Box("ThanksText", panel, 60f, 92f, 880f, 44f), "끝까지 함께해 주셔서 고마워요. 농부님의 기록이에요.", 27f, Kit.Soft).Fit(15f);
            string[] labels = { "걸린 시간", "최고 기록", "이번 농장에서 모은 귤", "직접 딴 횟수", "지은 건물", "잡은 황금 유자" };
            var texts = new TextMeshProUGUI[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                RectTransform cell = Kit.Box($"Record{i + 1}", panel, 60f + i % 2 * 446f, 152f + i / 2 * 150f, 434f, 138f);
                Kit.Picture(cell, Kit.Ui(i == 0 ? "panel_gold" : "panel_card"), null, false, 1.4f);
                Kit.Text(Kit.Box("LabelText", cell, 20f, 16f, 394f, 36f), labels[i], 24f, Kit.Soft).Fit(14f);
                texts[i] = Kit.Text(Kit.Box("ValueText", cell, 20f, 54f, 394f, 66f), "0", 42f, Kit.Orange).Fit(18f);
            }

            (Button stay, _) = Kit.TextButton("StayButton", panel, 60f, 640f, 424f, 112f, "왕국 더 키우기", "button_green", 35f);
            (Button again, _) = Kit.TextButton("RebirthButton", panel, 516f, 640f, 424f, 112f, "새 농장 시작하기", "button_orange", 35f);
            Kit.Text(Kit.Box("GuideText", panel, 60f, 764f, 880f, 44f), "새 농장은 아래 메뉴에서 언제든 시작할 수 있어요.", 22f, Kit.Soft).Fit(13f);
            var confetti = Instantiate($"{EffectRoot}/ConfettiParticle", game).GetComponent<ParticleSystem>();
            confetti.transform.localPosition = new Vector3(0f, 6f, 0f);
            var existing = (Button)new SerializedObject(popup).FindProperty("_closeButtons").GetArrayElementAtIndex(0).objectReferenceValue;
            return Kit.Set(
                popup,
                ("_timeText", texts[0]), ("_bestText", texts[1]), ("_earnedText", texts[2]), ("_clickText", texts[3]), ("_buildingText", texts[4]), ("_yuzuText", texts[5]),
                ("_rebirthButton", again), ("_rebirthPopup", rebirth), ("_confetti", confetti), ("_closeButtons", new Object[] { existing, stay }));
        }

        // ---------------------------------------------------------------- 두 씬이 함께 쓰는 것
        private static Camera CreateCamera()
        {
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(58, 35, 22, 255);
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<CameraFitter>();
            return camera;
        }

        private static void CreateAudio()
        {
            var audio = new GameObject("AudioManager");
            AudioSource music = audio.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            var sounds = new Object[8];
            for (int i = 0; i < sounds.Length; i++)
            {
                AudioSource source = audio.AddComponent<AudioSource>();
                source.playOnAwake = false;
                sounds[i] = source;
            }

            Kit.Set(audio.AddComponent<AudioManager>(), ("_soundTable", Kit.Data<SoundTableSO>("SoundTable")), ("_musicSource", music), ("_soundSources", sounds));
        }

        private static void CreateEventSystem(Transform parent)
        {
            var system = new GameObject("EventSystem");
            system.transform.SetParent(parent, false);
            system.AddComponent<EventSystem>();
            system.AddComponent<InputSystemUIInputModule>();
        }

        private static RectTransform CreateCanvas(string name, Transform parent, Camera camera, int order)
        {
            // 엔딩의 색종이가 팝업 앞에 보이도록 카메라 공간에 그린다
            var canvas = new GameObject(name).AddComponent<Canvas>();
            canvas.gameObject.layer = LayerMask.NameToLayer("UI");
            canvas.transform.SetParent(parent, false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5f;
            canvas.sortingOrder = order;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            // 편집하는 동안의 화면 비율과 상관없이 1920×1080으로 배치한다
            var rect = (RectTransform)canvas.transform;
            rect.sizeDelta = new Vector2(1920f, 1080f);
            return rect;
        }

        private static UI_SceneFader CreateFader(RectTransform canvas)
        {
            RectTransform rect = Kit.Stretch("SceneFader", canvas);
            Kit.Picture(rect, null, new Color32(58, 35, 22, 255), true);
            rect.gameObject.AddComponent<CanvasGroup>();
            return rect.gameObject.AddComponent<UI_SceneFader>();
        }

        private static Sprite Background(string name) => Kit.Load<Sprite>($"Assets/03_Sprite/CitrusFarm/Background/background_{name}.png");

        private static GameObject Instantiate(string path, Transform parent)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(Kit.Prefab(path));
            instance.transform.SetParent(parent, false);
            return instance;
        }

        private static void Let<T>(this T value, System.Action<T> action) => action(value);
    }
}

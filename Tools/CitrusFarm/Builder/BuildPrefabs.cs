// 상점 항목, 공지 줄, 업적 칸, 떠오르는 숫자, 농장 자리, 파티클 프리팹을 만드는 에디터 스크립트.
namespace CitrusFarm.Builder
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public static class BuildPrefabs
    {
        private const string UiRoot = "UI/CitrusFarm";
        private const string IngameRoot = "Ingame/CitrusFarm";
        private const string EffectRoot = "Effect/CitrusFarm";

        public static string Run()
        {
            BuildingItem();
            ResearchItem();
            NoticeItem();
            AchievementItem();
            Floater();
            Plots();
            Particles();
            return "프리팹 완료";
        }

        private static void BuildingItem()
        {
            RectTransform root = Kit.Box("UI_BuildingItem", null, 0f, 0f, 560f, 102f);
            Button button = CardButton(root, false);
            Image icon = Kit.Picture(Kit.Box("Icon", root, 12f, 7f, 88f, 88f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI name = Kit.Text(Kit.Box("NameText", root, 108f, 10f, 220f, 36f), "건물 이름", 28f, Kit.Brown, TextAlignmentOptions.Left).Fit();
            TextMeshProUGUI description = Kit.Text(Kit.Box("DescriptionText", root, 108f, 71f, 330f, 24f), "건물 설명", 17f, Kit.Soft, TextAlignmentOptions.Left).Fit(12f);
            TextMeshProUGUI production = Kit.Text(Kit.Box("ProductionText", root, 108f, 45f, 220f, 26f), "한 채에 초당 +0", 19f, Kit.Green, TextAlignmentOptions.Left).Fit(12f);
            RectTransform cost = Kit.Box("Cost", root, 334f, 14f, 146f, 52f);
            Kit.Picture(Kit.Box("Icon", cost, 0f, 8f, 36f, 36f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI costText = Kit.Text(Kit.Box("CostText", cost, 40f, 6f, 106f, 40f), "0", 27f, Kit.Orange, TextAlignmentOptions.Left).Fit();
            TextMeshProUGUI amount = Kit.Text(Kit.Box("AmountText", root, 444f, 67f, 104f, 26f), "×1", 18f, Kit.Soft, TextAlignmentOptions.Right).Fit(12f);
            TextMeshProUGUI count = Kit.Text(Kit.Box("CountText", root, 484f, 16f, 64f, 52f), "0", 40f, Kit.Brown, TextAlignmentOptions.Right).Fit();
            Kit.Set(
                root.gameObject.AddComponent<UI_BuildingItem>(),
                ("_button", button), ("_background", root.GetComponent<Image>()), ("_affordableSprite", Kit.Ui("panel_card")), ("_normalSprite", Kit.Ui("panel_card_off")),
                ("_icon", icon), ("_nameText", name), ("_descriptionText", description), ("_productionText", Kit.Number(production, "한 채에 초당 +", "", true)),
                ("_costText", Kit.Number(costText)), ("_amountText", amount), ("_countText", count));
            Kit.SavePrefab(root.gameObject, $"{UiRoot}/UI_BuildingItem");
        }

        private static void ResearchItem()
        {
            RectTransform root = Kit.Box("UI_ResearchItem", null, 0f, 0f, 560f, 96f);
            Button button = CardButton(root, false);
            Image icon = Kit.Picture(Kit.Box("Icon", root, 14f, 12f, 72f, 72f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI name = Kit.Text(Kit.Box("NameText", root, 98f, 14f, 290f, 36f), "연구 이름", 27f, Kit.Brown, TextAlignmentOptions.Left).Fit();
            TextMeshProUGUI description = Kit.Text(Kit.Box("DescriptionText", root, 98f, 52f, 290f, 28f), "연구 효과", 18f, Kit.Soft, TextAlignmentOptions.Left).Fit(12f);
            RectTransform cost = Kit.Box("Cost", root, 396f, 26f, 152f, 44f);
            Kit.Picture(Kit.Box("Icon", cost, 0f, 5f, 34f, 34f), Kit.Ui("icon_tangerine"));
            TextMeshProUGUI costText = Kit.Text(Kit.Box("CostText", cost, 38f, 2f, 114f, 40f), "0", 26f, Kit.Orange, TextAlignmentOptions.Left).Fit();
            RectTransform locked = Kit.Box("Lock", root, 390f, 14f, 158f, 68f);
            Kit.Picture(Kit.Box("Icon", locked, 62f, 0f, 36f, 36f), Kit.Ui("icon_lock"));
            TextMeshProUGUI lockText = Kit.Text(Kit.Box("LockText", locked, 0f, 40f, 158f, 26f), "건물 5", 18f, Kit.Soft).Fit(12f);
            RectTransform done = Kit.Box("Done", root, 446f, 20f, 56f, 56f);
            Kit.Picture(done, Kit.Ui("icon_check"));
            Kit.Set(
                root.gameObject.AddComponent<UI_ResearchItem>(),
                ("_button", button), ("_background", root.GetComponent<Image>()), ("_affordableSprite", Kit.Ui("panel_card")), ("_normalSprite", Kit.Ui("panel_card_off")),
                ("_doneSprite", Kit.Ui("panel_green")), ("_icon", icon), ("_nameText", name), ("_descriptionText", description), ("_costRoot", cost.gameObject),
                ("_costText", Kit.Number(costText)), ("_lockRoot", locked.gameObject), ("_lockText", lockText), ("_doneRoot", done.gameObject));
            Kit.SavePrefab(root.gameObject, $"{UiRoot}/UI_ResearchItem");
        }

        private static Button CardButton(RectTransform root, bool hasSound)
        {
            // 살 수 없는 카드는 그림이 이미 회색이라 조금만 어둡게 한다
            Button button = Kit.Button(root, Kit.Ui("panel_card"), hasSound, 1.6f);
            ColorBlock colors = button.colors;
            colors.disabledColor = new Color(0.9f, 0.88f, 0.86f, 1f);
            button.colors = colors;
            return button;
        }

        private static void NoticeItem()
        {
            RectTransform root = Kit.Box("UI_NoticeItem", null, 0f, 0f, 400f, 104f);
            Button button = Kit.Button(root, Kit.Ui("panel_card"), true, 1.6f);
            TextMeshProUGUI type = Kit.Text(Kit.Box("TypeText", root, 20f, 14f, 120f, 26f), "공지", 19f, Kit.Orange, TextAlignmentOptions.Left).Fit(12f);
            TextMeshProUGUI date = Kit.Text(Kit.Box("DateText", root, 230f, 14f, 150f, 26f), "2026.12.24", 17f, Kit.Soft, TextAlignmentOptions.Right).Fit(12f);
            TextMeshProUGUI title = Kit.Text(Kit.Box("TitleText", root, 20f, 42f, 360f, 48f), "공지 제목", 23f, Kit.Brown, TextAlignmentOptions.Left).Fit(15f);
            Kit.Set(
                root.gameObject.AddComponent<UI_NoticeItem>(),
                ("_button", button), ("_background", root.GetComponent<Image>()), ("_selectedSprite", Kit.Ui("panel_gold")), ("_normalSprite", Kit.Ui("panel_card")),
                ("_typeText", type), ("_titleText", title), ("_dateText", date));
            Kit.SavePrefab(root.gameObject, $"{UiRoot}/UI_NoticeItem");
        }

        private static void AchievementItem()
        {
            RectTransform root = Kit.Box("UI_AchievementItem", null, 0f, 0f, 500f, 128f);
            Image background = Kit.Picture(root, Kit.Ui("panel_card_off"), null, false, 1.6f);
            Kit.Picture(Kit.Box("Icon", root, 16f, 26f, 76f, 76f), Kit.Ui("icon_trophy"));
            TextMeshProUGUI name = Kit.Text(Kit.Box("NameText", root, 104f, 14f, 280f, 36f), "업적 이름", 26f, Kit.Brown, TextAlignmentOptions.Left).Fit();
            TextMeshProUGUI bonus = Kit.Text(Kit.Box("BonusText", root, 390f, 14f, 92f, 36f), "+1%", 26f, Kit.Orange, TextAlignmentOptions.Right).Fit();
            TextMeshProUGUI description = Kit.Text(Kit.Box("DescriptionText", root, 104f, 50f, 378f, 28f), "업적 조건", 18f, Kit.Soft, TextAlignmentOptions.Left).Fit(12f);
            RectTransform bar = Kit.Box("Gauge", root, 104f, 84f, 378f, 28f);
            UI_Gauge gauge = Kit.Gauge(bar, new Color32(255, 176, 48, 255), 3f);
            TextMeshProUGUI progress = Kit.Text(Kit.Stretch("ProgressText", bar), "0 / 100", 17f, Color.white, TextAlignmentOptions.Center, true).Fit(11f);
            Kit.Set(
                root.gameObject.AddComponent<UI_AchievementItem>(),
                ("_background", background), ("_doneSprite", Kit.Ui("panel_gold")), ("_normalSprite", Kit.Ui("panel_card_off")), ("_nameText", name),
                ("_descriptionText", description), ("_bonusText", bonus), ("_gauge", gauge), ("_progressText", progress));
            Kit.SavePrefab(root.gameObject, $"{UiRoot}/UI_AchievementItem");
        }

        private static void Floater()
        {
            TextMeshPro text = WorldText("Floater", null, Vector3.zero, "+1", 6f, 500);
            text.rectTransform.sizeDelta = new Vector2(6f, 1.2f);
            Kit.Set(text.gameObject.AddComponent<Floater>(), ("_text", text));
            Kit.SavePrefab(text.gameObject, $"{IngameRoot}/Floater");
        }

        private static void Plots()
        {
            // 건물마다 그림 네 개의 자리와 크기. 앞(아래)에 있는 그림이 나중에 그려진다
            Plot("duck", new Vector2(0.1f, 0.35f), (0f, 0f, 0.32f), (-0.95f, 0.2f, 0.27f), (0.95f, 0.15f, 0.27f), (0.45f, -0.5f, 0.25f));
            Plot("tree", new Vector2(0f, 0.55f), (0f, 0f, 0.5f), (-0.95f, 0.25f, 0.4f), (0.9f, 0.3f, 0.4f), (0.55f, -0.35f, 0.36f));
            Plot("greenhouse", new Vector2(0f, 0.4f), (0f, 0f, 0.46f), (-1.1f, 0.2f, 0.36f), (1.1f, 0.2f, 0.36f), (0.6f, -0.35f, 0.32f));
            Plot("juicer", new Vector2(0f, 0.5f), (0f, 0f, 0.48f), (-1.05f, 0.2f, 0.36f), (1.05f, 0.2f, 0.36f), (0.6f, -0.4f, 0.32f));
            Plot("spa", new Vector2(0f, 0.35f), (0f, 0f, 0.5f), (-1.05f, 0.25f, 0.36f), (1.05f, 0.25f, 0.36f), (0.5f, -0.45f, 0.32f));
            Plot("train", new Vector2(0f, 0.45f), (0f, 0f, 0.5f), (-1.45f, 0.1f, 0.38f), (1.4f, 0.1f, 0.38f), (0.3f, -0.55f, 0.34f));
            Plot("airship", new Vector2(0f, 0.42f), (0f, 0f, 0.42f), (-1.35f, 0.5f, 0.3f), (1.3f, 0.45f, 0.3f), (0.75f, -0.75f, 0.26f));
            Plot("worldtree", new Vector2(0f, 1.1f), (0f, 0f, 1.02f), (-1.75f, -0.45f, 0.5f), (1.6f, -0.5f, 0.5f), (0.95f, -0.85f, 0.42f));
        }

        private static void Plot(string id, Vector2 badge, params (float X, float Y, float Scale)[] spots)
        {
            var root = new GameObject($"Plot_{id}");
            var visuals = new Transform[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                (float x, float y, float scale) = spots[i];
                SpriteRenderer visual = Kit.Renderer($"Visual{i + 1}", root.transform, x, y, scale, Kit.Ingame($"building_{id}"), Mathf.RoundToInt(-y * 10f));
                visual.gameObject.SetActive(false);
                visuals[i] = visual.transform;
            }

            SpriteRenderer sign = Kit.Renderer("Badge", root.transform, badge.x, badge.y - 1.35f, 0.5f, Kit.Ui("panel_cream"), 20);
            sign.drawMode = SpriteDrawMode.Sliced;
            sign.size = new Vector2(1.3f, 0.95f);
            TextMeshPro count = WorldText("CountText", sign.transform, Vector3.zero, "0", 5f, 21);
            count.fontSharedMaterial = Kit.Font.material;
            count.color = Kit.Brown;
            count.rectTransform.sizeDelta = new Vector2(1.2f, 0.8f);
            root.AddComponent<UnityEngine.Rendering.SortingGroup>();
            Kit.Set(root.AddComponent<FarmPlot>(), ("_buildingId", id), ("_visuals", visuals), ("_badge", sign.gameObject), ("_countText", count));
            Kit.SavePrefab(root, $"{IngameRoot}/Plot_{id}");
        }

        private static TextMeshPro WorldText(string name, Transform parent, Vector3 position, string content, float size, int order)
        {
            var text = new GameObject(name).AddComponent<TextMeshPro>();
            text.transform.SetParent(parent, false);
            text.transform.localPosition = position;
            text.font = Kit.Font;
            text.fontSharedMaterial = Kit.Outline;
            text.text = content;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.sortingOrder = order;
            return text;
        }

        private static void Particles()
        {
            // 귤을 딸 때 튀는 귤과 나뭇잎
            Burst("FruitParticle", "particle_tangerine", 60, 0.7f, new Vector2(2.5f, 5f), new Vector2(0.28f, 0.42f), 1.6f, 400);
            Burst("LeafParticle", "particle_leaf", 60, 0.9f, new Vector2(1.5f, 4f), new Vector2(0.22f, 0.34f), 1f, 401);

            // 건물을 지을 때와 유자를 잡을 때 튀는 반짝이
            Burst("BuildParticle", "particle_sparkle", 60, 0.7f, new Vector2(1.5f, 3.5f), new Vector2(0.2f, 0.4f), 0.3f, 300);
            Burst("YuzuParticle", "particle_sparkle", 80, 1f, new Vector2(2f, 6f), new Vector2(0.25f, 0.6f), 0.5f, 450);

            // 엔딩에서 흩날리는 색종이. 팝업보다 앞에 그린다
            ParticleSystem confetti = Rain("ConfettiParticle", "particle_confetti", 45f, 6f, new Vector2(-2.6f, -1.6f), new Vector2(0.16f, 0.32f), 1100);
            ParticleSystem.MainModule main = confetti.main;
            main.loop = false;
            main.duration = 5f;
            main.startRotation = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
            var colors = new Gradient { mode = GradientMode.Fixed };
            colors.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color32(255, 127, 80, 255), 0.2f), new GradientColorKey(new Color32(255, 210, 63, 255), 0.4f),
                    new GradientColorKey(new Color32(95, 181, 72, 255), 0.6f), new GradientColorKey(new Color32(255, 179, 193, 255), 0.8f),
                    new GradientColorKey(new Color32(127, 220, 207, 255), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            main.startColor = new ParticleSystem.MinMaxGradient(colors) { mode = ParticleSystemGradientMode.RandomColor };
            ParticleSystem.RotationOverLifetimeModule spin = confetti.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-4f, 4f);
            Kit.SavePrefab(confetti.gameObject, $"{EffectRoot}/ConfettiParticle");

            // 한파에 내리는 눈과 황금 들판에 떠다니는 빛
            ParticleSystem snow = Rain("SnowParticle", "particle_snow", 40f, 7f, new Vector2(-1.7f, -1.1f), new Vector2(0.09f, 0.26f), 350);
            Kit.SavePrefab(snow.gameObject, $"{EffectRoot}/SnowParticle");
            ParticleSystem sparkle = Rain("SparkleParticle", "particle_sparkle", 5f, 4f, new Vector2(0.15f, 0.5f), new Vector2(0.12f, 0.28f), 340);
            ParticleSystem.ShapeModule area = sparkle.shape;
            area.scale = new Vector3(19f, 8f, 0f);
            ParticleSystem.ColorOverLifetimeModule color = sparkle.colorOverLifetime;
            color.enabled = true;
            color.color = Fade(0f, 1f, 0f);
            Kit.SavePrefab(sparkle.gameObject, $"{EffectRoot}/SparkleParticle");
        }

        private static ParticleSystem Create(string name, string sprite, int max, int order)
        {
            var particle = new GameObject(name).AddComponent<ParticleSystem>();
            particle.Stop();
            ParticleSystem.MainModule main = particle.main;
            main.playOnAwake = false;
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.TextureSheetAnimationModule sheet = particle.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.SetSprite(0, Kit.Ingame(sprite));
            var renderer = particle.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = Kit.Unlit;
            renderer.sortingOrder = order;
            return particle;
        }

        private static void Burst(string name, string sprite, int max, float lifetime, Vector2 speed, Vector2 size, float gravity, int order)
        {
            // Emit으로만 뿜으므로 저절로 나오는 것은 끈다
            ParticleSystem particle = Create(name, sprite, max, order);
            ParticleSystem.MainModule main = particle.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.7f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
            main.gravityModifier = gravity;
            ParticleSystem.EmissionModule emission = particle.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = particle.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;
            ParticleSystem.RotationOverLifetimeModule rotation = particle.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-3f, 3f);
            ParticleSystem.ColorOverLifetimeModule color = particle.colorOverLifetime;
            color.enabled = true;
            color.color = Fade(1f, 1f, 0f);
            Kit.SavePrefab(particle.gameObject, $"{EffectRoot}/{name}");
        }

        private static ParticleSystem Rain(string name, string sprite, float rate, float lifetime, Vector2 fall, Vector2 size, int order)
        {
            ParticleSystem particle = Create(name, sprite, 400, order);
            ParticleSystem.MainModule main = particle.main;
            main.loop = true;
            main.startLifetime = lifetime;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            ParticleSystem.EmissionModule emission = particle.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = particle.shape;
            shape.shapeType = ParticleSystemShapeType.Rectangle;
            shape.scale = new Vector3(22f, 0.2f, 0f);
            ParticleSystem.VelocityOverLifetimeModule velocity = particle.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.6f, 0.3f);
            velocity.y = new ParticleSystem.MinMaxCurve(fall.x, fall.y);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            return particle;
        }

        private static ParticleSystem.MinMaxGradient Fade(float start, float middle, float end)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(start, 0f), new GradientAlphaKey(middle, 0.5f), new GradientAlphaKey(end, 1f) });
            return new ParticleSystem.MinMaxGradient(gradient);
        }
    }
}

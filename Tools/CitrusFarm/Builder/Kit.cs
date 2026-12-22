// 프리팹과 씬을 만들 때 함께 쓰는 도구. 화면 좌표는 왼쪽 위가 (0, 0)인 1920×1080을 쓴다.
namespace CitrusFarm.Builder
{
    using System.IO;
    using TMPro;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.UI;

    public static class Kit
    {
        public const string PrefabRoot = "Assets/02_Prefab";
        public static readonly Color Brown = new Color32(74, 44, 28, 255);
        public static readonly Color Soft = new Color32(128, 92, 64, 255);
        public static readonly Color Orange = new Color32(214, 104, 20, 255);
        public static readonly Color Green = new Color32(58, 128, 44, 255);

        public static TMP_FontAsset Font => Load<TMP_FontAsset>("Assets/06_Font/CitrusFarm/CitrusFont.asset");

        public static Material Outline => Load<Material>("Assets/06_Font/CitrusFarm/CitrusFont Outline.mat");

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            return asset != null ? asset : throw new FileNotFoundException(path);
        }

        public static Sprite Ui(string name) => Load<Sprite>($"Assets/03_Sprite/CitrusFarm/UI/{name}.png");

        public static Sprite Ingame(string name) => Load<Sprite>($"Assets/03_Sprite/CitrusFarm/Ingame/{name}.png");

        // 조명을 쓰지 않는 게임이라 빛 계산이 없는 재질을 쓴다
        public static Material Unlit => Load<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

        public static SpriteRenderer Renderer(string name, Transform parent, float x, float y, float scale, Sprite sprite, int order)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            renderer.transform.localPosition = new Vector3(x, y, 0f);
            renderer.transform.localScale = Vector3.one * scale;
            renderer.sprite = sprite;
            renderer.sharedMaterial = Unlit;
            renderer.sortingOrder = order;
            return renderer;
        }

        public static T Data<T>(string name) where T : Object => Load<T>($"Assets/07_Data/CitrusFarm/{name}.asset");

        public static GameObject Prefab(string path) => Load<GameObject>($"{PrefabRoot}/{path}.prefab");

        // 부모의 왼쪽 위에서 (x, y)만큼 떨어진 자리에 놓는다
        public static RectTransform Box(string name, Transform parent, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.gameObject.layer = LayerMask.NameToLayer("UI");
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x + width / 2f, -y - height / 2f);
            return rect;
        }

        // 부모를 가득 채운다
        public static RectTransform Stretch(string name, Transform parent, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            RectTransform rect = Box(name, parent, 0f, 0f, 0f, 0f);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        // 화면의 가장자리에 붙인다. 화면 비율이 달라져도 그 자리를 지킨다
        public static RectTransform Anchor(RectTransform rect, float x, float y)
        {
            Vector3 position = rect.localPosition;
            rect.anchorMin = rect.anchorMax = new Vector2(x, y);
            rect.localPosition = position;
            return rect;
        }

        public static Image Picture(RectTransform rect, Sprite sprite, Color? color = null, bool raycast = false, float slice = 1f)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color ?? Color.white;
            image.raycastTarget = raycast;
            bool isSliced = sprite != null && sprite.border.sqrMagnitude > 0f;
            image.type = isSliced ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier = slice;
            image.preserveAspect = !isSliced && sprite != null;
            return image;
        }

        public static TextMeshProUGUI Text(RectTransform rect, string content, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, bool outline = false)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = Font;
            text.fontSharedMaterial = outline ? Outline : Font.material;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = align;
            text.raycastTarget = false;
            text.richText = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        // 칸보다 길면 글자를 줄인다
        public static TextMeshProUGUI Fit(this TextMeshProUGUI text, float minimum = 14f)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = minimum;
            text.fontSizeMax = text.fontSize;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        public static Button Button(RectTransform rect, Sprite sprite, bool hasSound = true, float slice = 1f)
        {
            Image image = Picture(rect, sprite, null, true, slice);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1f, 1f, 1f);
            colors.pressedColor = new Color(0.86f, 0.86f, 0.86f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.72f, 0.7f, 0.68f, 1f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;
            Set(rect.gameObject.AddComponent<UI_ButtonEffect>(), ("_hasSound", hasSound));
            return button;
        }

        public static (Button Button, TextMeshProUGUI Text) TextButton(string name, Transform parent, float x, float y, float width, float height, string content, string sprite = "button_orange", float size = 30f)
        {
            RectTransform rect = Box(name, parent, x, y, width, height);
            Button button = Button(rect, Ui(sprite), true, 128f / Mathf.Max(64f, Mathf.Min(height * 1.35f, 128f)));
            TextMeshProUGUI text = Text(Stretch("Text", rect, 18f, 6f, 18f, 14f), content, size, Color.white, TextAlignmentOptions.Center, true).Fit();
            return (button, text);
        }

        public static UI_Gauge Gauge(RectTransform rect, Color fill, float slice = 2.4f)
        {
            Picture(rect, Ui("panel_white"), new Color32(74, 44, 28, 255), false, slice);
            RectTransform area = Stretch("Area", rect, 4f, 4f, 4f, 4f);
            Picture(area, Ui("panel_white"), new Color32(120, 92, 72, 255), false, slice);
            RectTransform bar = Stretch("Fill", area);
            Picture(bar, Ui("panel_white"), fill, false, slice);
            bar.anchorMax = new Vector2(0.5f, 1f);
            var gauge = rect.gameObject.AddComponent<UI_Gauge>();
            Set(gauge, ("_fill", bar));
            return gauge;
        }

        public static UI_NumberText Number(TextMeshProUGUI text, string prefix = "", string suffix = "", bool fraction = false)
        {
            var number = text.gameObject.AddComponent<UI_NumberText>();
            Set(number, ("_prefix", prefix), ("_suffix", suffix), ("_showFraction", fraction));
            return number;
        }

        // 위아래로 넘기는 목록을 만들고 내용이 들어갈 자리를 돌려준다
        public static RectTransform Scroll(RectTransform rect, float spacing, int columns = 1, Vector2 cell = default)
        {
            Picture(rect, null, new Color(1f, 1f, 1f, 0f), true);
            RectTransform viewport = Stretch("Viewport", rect);
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = Stretch("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            if (columns == 1)
            {
                var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = spacing;
                layout.padding = new RectOffset(4, 4, 4, 4);
                layout.childControlHeight = false;
                layout.childControlWidth = true;
                layout.childForceExpandHeight = false;
            }
            else
            {
                var grid = content.gameObject.AddComponent<GridLayoutGroup>();
                grid.spacing = new Vector2(spacing, spacing);
                grid.padding = new RectOffset(4, 4, 4, 4);
                grid.cellSize = cell;
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = columns;
            }

            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = rect.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.08f;
            scroll.scrollSensitivity = 40f;
            return content;
        }

        // private 필드를 이름으로 채운다. 이름이 틀리면 바로 멈춘다
        public static T Set<T>(T target, params (string Field, object Value)[] values) where T : Object
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field) ?? throw new System.ArgumentException($"{target.GetType().Name}.{field}");
                if (value is System.Array array)
                {
                    property.arraySize = array.Length;
                    for (int i = 0; i < array.Length; i++)
                    {
                        Assign(property.GetArrayElementAtIndex(i), array.GetValue(i));
                    }
                }
                else
                {
                    Assign(property, value);
                }
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return target;
        }

        public static GameObject SavePrefab(GameObject instance, string path)
        {
            string full = $"{PrefabRoot}/{path}.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, full);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static void Assign(SerializedProperty property, object value)
        {
            switch (value)
            {
                case Object reference:
                    property.objectReferenceValue = reference;
                    if (property.objectReferenceValue == null)
                    {
                        throw new System.ArgumentException($"{property.propertyPath}에 {reference.GetType().Name}을 넣을 수 없습니다.");
                    }

                    break;
                case string text: property.stringValue = text; break;
                case bool flag: property.boolValue = flag; break;
                case int number: property.intValue = number; break;
                case float number: property.floatValue = number; break;
                case Vector2 vector: property.vector2Value = vector; break;
                case Color color: property.colorValue = color; break;
                case System.Enum option: property.intValue = System.Convert.ToInt32(option); break;
                default: throw new System.ArgumentException($"{property.propertyPath}: {value?.GetType().Name ?? "null"}");
            }
        }
    }
}

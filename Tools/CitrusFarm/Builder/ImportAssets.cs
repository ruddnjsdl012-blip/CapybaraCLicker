// 그림과 소리의 임포트 설정을 맞추고, 글꼴과 기획 에셋을 만드는 에디터 스크립트.
// 실행: python Tools/CitrusFarm/Builder/build.py assets
namespace CitrusFarm.Builder
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using CitrusFarm.Domain;
    using TMPro;
    using UnityEditor;
    using UnityEditor.U2D;
    using UnityEngine;
    using UnityEngine.TextCore.LowLevel;
    using UnityEngine.U2D;

    public static class ImportAssets
    {
        private const string SpriteRoot = "Assets/03_Sprite/CitrusFarm";
        private const string AudioRoot = "Assets/05_Audio/CitrusFarm";
        private const string FontRoot = "Assets/06_Font/CitrusFarm";
        private const string DataRoot = "Assets/07_Data/CitrusFarm";

        public static string Run()
        {
            AssetDatabase.Refresh();
            ImportSprites();
            ImportAudio();
            string missing = CreateFont();
            CreateAtlases();
            CreateData();
            AssetDatabase.SaveAssets();
            return $"완료. 글꼴에 없는 글자: [{missing}]";
        }

        private static void ImportSprites()
        {
            // 9-slice로 늘리는 그림의 테두리 (왼쪽, 아래, 오른쪽, 위)
            var borders = new Dictionary<string, Vector4>
            {
                ["button_"] = new Vector4(40, 50, 40, 40),
                ["panel_white"] = new Vector4(24, 24, 24, 24),
                ["panel_"] = new Vector4(42, 42, 42, 42),
                ["popup_frame"] = new Vector4(70, 70, 70, 70),
            };
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SpriteRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = path.Contains("/UI/") || path.Contains("/Background/") || path.Contains("/Story/")
                    ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
                settings.spriteGenerateFallbackPhysicsShape = false;
                KeyValuePair<string, Vector4> border = borders.FirstOrDefault(pair => name.StartsWith(pair.Key));
                settings.spriteBorder = border.Key == null ? Vector4.zero : border.Value;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
        }

        private static void ImportAudio()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioRoot }))
            {
                // 음악은 압축한 채 틀고, 짧은 효과음은 풀어 두어 늦지 않게 낸다
                string path = AssetDatabase.GUIDToAssetPath(guid);
                bool isMusic = Path.GetFileName(path).StartsWith("bgm_");
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = isMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = isMusic ? 0.6f : 0.7f;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = true;
                importer.SaveAndReimport();
            }
        }

        private static string CreateFont()
        {
            Directory.CreateDirectory(FontRoot);
            string mainPath = $"{FontRoot}/CitrusFont.asset";
            string characters = File.ReadAllText("Tools/CitrusFarm/Builder/characters.txt");
            var source = AssetDatabase.LoadAssetAtPath<Font>("Assets/06_Font/ONE-Mobile-POP.otf");

            // 공지처럼 나중에 서버가 보내는 새 글자는 예비 글꼴이 그때그때 만든다
            TMP_FontAsset fallback = CreateFontAsset(source, $"{FontRoot}/CitrusFont Fallback.asset", 48, 5, 1024, AtlasPopulationMode.Dynamic);

            // 게임이 쓰는 글자는 미리 구워 두고 바뀌지 않게 잠근다
            TMP_FontAsset main = CreateFontAsset(source, mainPath, 56, 7, 2048, AtlasPopulationMode.Dynamic);
            main.TryAddCharacters(characters, out string missing);
            main.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
            main.atlasPopulationMode = AtlasPopulationMode.Static;
            EditorUtility.SetDirty(main);

            // 그림 위에 놓는 글자는 갈색 테두리를 두른다
            string outlinePath = $"{FontRoot}/CitrusFont Outline.mat";
            var outline = AssetDatabase.LoadAssetAtPath<Material>(outlinePath);
            if (outline == null)
            {
                outline = new Material(main.material);
                AssetDatabase.CreateAsset(outline, outlinePath);
            }

            outline.CopyPropertiesFromMaterial(main.material);
            outline.EnableKeyword("OUTLINE_ON");
            outline.SetFloat("_FaceDilate", 0.18f);
            outline.SetFloat("_OutlineWidth", 0.24f);
            outline.SetColor("_OutlineColor", new Color32(74, 44, 28, 255));
            EditorUtility.SetDirty(outline);
            return missing;
        }

        private static TMP_FontAsset CreateFontAsset(Font source, string path, int size, int padding, int atlas, AtlasPopulationMode mode)
        {
            // 이미 있으면 지우고 다시 만들되, 참조가 끊기지 않게 GUID는 지킨다
            string meta = File.Exists(path + ".meta") ? File.ReadAllText(path + ".meta") : null;
            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, size, padding, GlyphRenderMode.SDFAA, atlas, atlas, mode, false);
            font.name = Path.GetFileNameWithoutExtension(path);
            if (meta != null)
            {
                AssetDatabase.DeleteAsset(path);
                File.WriteAllText(path + ".meta", meta);
            }

            AssetDatabase.CreateAsset(font, path);
            font.material.name = font.name + " Material";
            font.material.shader = Shader.Find("TextMeshPro/Mobile/Distance Field");
            font.atlasTexture.name = font.name + " Atlas";
            AssetDatabase.AddObjectToAsset(font.material, font);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            EditorUtility.SetDirty(font);
            return font;
        }

        private static void CreateAtlases()
        {
            // 한 화면에 함께 나오는 그림끼리 묶어 그리기 호출을 줄인다
            CreateAtlas($"{SpriteRoot}/CitrusUI.spriteatlasv2", $"{SpriteRoot}/UI");
            CreateAtlas($"{SpriteRoot}/CitrusIngame.spriteatlasv2", $"{SpriteRoot}/Ingame");
        }

        private static void CreateAtlas(string path, string folder)
        {
            // 이 프로젝트는 Sprite Atlas V2를 쓰므로 에셋을 저장한 뒤 임포터에서 설정한다
            var atlas = new SpriteAtlasAsset();
            atlas.Add(new[] { AssetDatabase.LoadAssetAtPath<Object>(folder) });
            SpriteAtlasAsset.Save(atlas, path);
            AssetDatabase.ImportAsset(path);
            var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(path);
            importer.packingSettings = new SpriteAtlasPackingSettings { enableRotation = false, enableTightPacking = false, enableAlphaDilation = true, padding = 4 };
            importer.textureSettings = new SpriteAtlasTextureSettings { filterMode = FilterMode.Bilinear, sRGB = true };
            TextureImporterPlatformSettings platform = importer.GetPlatformSettings("DefaultTexturePlatform");
            platform.maxTextureSize = 2048;
            platform.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SetPlatformSettings(platform);
            importer.SaveAndReimport();
        }

        private static void CreateData()
        {
            Directory.CreateDirectory(DataRoot);
            LoadOrCreate<ServerConfigSO>("ServerConfig");

            // 이름표마다 그림을 잇는다
            var art = new SerializedObject(LoadOrCreate<FarmArtSO>("FarmArt"));
            string[] ids = { "duck", "tree", "greenhouse", "juicer", "spa", "train", "airship", "worldtree" };
            SerializedProperty buildings = art.FindProperty("_buildings");
            buildings.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                buildings.GetArrayElementAtIndex(i).FindPropertyRelative("_id").stringValue = ids[i];
                buildings.GetArrayElementAtIndex(i).FindPropertyRelative("_sprite").objectReferenceValue = Sprite($"Ingame/building_{ids[i]}");
            }

            art.FindProperty("_tangerine").objectReferenceValue = Sprite("UI/icon_tangerine");
            art.FindProperty("_seed").objectReferenceValue = Sprite("UI/icon_seed");
            art.FindProperty("_harvest").objectReferenceValue = Sprite("UI/icon_storm");
            art.FindProperty("_hand").objectReferenceValue = Sprite("UI/icon_hand");
            art.FindProperty("_yuzu").objectReferenceValue = Sprite("Ingame/golden_yuzu");
            art.FindProperty("_kingdom").objectReferenceValue = Sprite("UI/icon_flag");
            art.ApplyModifiedPropertiesWithoutUndo();

            // SoundId와 MusicId의 순서대로 파일을 잇는다
            var table = new SerializedObject(LoadOrCreate<SoundTableSO>("SoundTable"));
            SetClips(table.FindProperty("_sounds"), new[]
            {
                "sfx_harvest", "sfx_build", "sfx_research", "sfx_yuzu_appear", "sfx_yuzu_catch", "sfx_button", "sfx_popup_open", "sfx_popup_close",
                "sfx_reward", "sfx_achievement", "sfx_error", "sfx_cold_start", "sfx_cold_clear", "sfx_roulette_tick", "sfx_rebirth", "sfx_kingdom",
            });
            SetClips(table.FindProperty("_musics"), new[] { "bgm_farm", "bgm_winter", "bgm_ending" });
            table.ApplyModifiedPropertiesWithoutUndo();
            CreateStory();
        }

        private static void CreateStory()
        {
            // 기승전결과 엔딩의 글
            (Chapter Chapter, string Picture, string Title, string Hint, string[] Lines)[] pages =
            {
                (Chapter.WitheredTree, "story_1_withered", "1장. 시든 귤나무", "귤 주스 가게를 열어 마을에 향기를 퍼뜨려요.", new[]
                {
                    "할머니가 물려주신 귤 농장에 돌아왔지만,\n남은 건 시든 귤나무 한 그루뿐이었어요.",
                    "카피바라는 따뜻한 욕조에 몸을 담그고 생각했어요.\n“일단… 귤부터 하나 따 볼까?”",
                    "카피바라를 눌러 귤을 따고,\n모은 귤로 오리 일꾼을 불러 보세요!",
                }),
                (Chapter.GreenAgain, "story_2_green", "2장. 돌아온 초록", "귤 비행선을 띄워 먼 나라에 귤을 배달해요.", new[]
                {
                    "새콤한 주스 향기가 언덕을 넘자,\n떠났던 이웃들이 하나둘 돌아왔어요.",
                    "메말랐던 땅에도 다시 초록이 돋았어요.\n귤은 이제 마을의 자랑이 됐어요.",
                    "“이 귤, 더 먼 곳에도 보내 보면 어떨까?”\n카피바라가 하늘을 올려다봤어요.",
                }),
                (Chapter.ColdWave, "story_3_winter", "3장. 귤 농장의 한파", "하늘에 닿는 귤 세계수를 심어요.", new[]
                {
                    "비행선이 처음 떠오른 날,\n갑자기 매서운 한파가 몰려왔어요.",
                    "꽁꽁 언 농장에서는\n귤이 절반밖에 자라지 않아요.",
                    "카피바라를 계속 눌러 욕조의 온기를 나눠 주세요.\n추위를 이겨 낸 귤은 더 달콤해진대요!",
                }),
                (Chapter.WorldTree, "story_4_worldtree", "4장. 하늘에 닿는 귤 세계수", "연구에서 귤 왕국을 선포해요.", new[]
                {
                    "추위를 견딘 씨앗 하나가 구름을 뚫고 자라났어요.\n전설로만 듣던 귤 세계수예요!",
                    "황금빛 들판에\n이웃 마을 친구들이 모두 모였어요.",
                    "“카피바라야,\n우리 여기에 귤 왕국을 세우자!”",
                }),
                (Chapter.Kingdom, "story_5_kingdom", "마지막 장. 카피바라 귤 왕국", "황금 씨앗을 모아 새 농장을 준비해요.", new[]
                {
                    "시든 나무 한 그루에서 시작한 농장이\n마침내 왕국이 됐어요.",
                    "왕관을 쓴 카피바라는 변함없이 욕조에 앉아\n머리 위에 귤 하나를 올렸어요.",
                    "“역시 귤은\n다 같이 먹어야 제맛이지.”",
                }),
            };
            var table = new SerializedObject(LoadOrCreate<StoryTableSO>("StoryTable"));
            SerializedProperty list = table.FindProperty("_pages");
            list.arraySize = pages.Length;
            for (int i = 0; i < pages.Length; i++)
            {
                SerializedProperty page = list.GetArrayElementAtIndex(i);
                page.FindPropertyRelative("_chapter").intValue = (int)pages[i].Chapter;
                page.FindPropertyRelative("_title").stringValue = pages[i].Title;
                page.FindPropertyRelative("_hint").stringValue = pages[i].Hint;
                page.FindPropertyRelative("_illustration").objectReferenceValue = Sprite($"Story/{pages[i].Picture}");
                SerializedProperty lines = page.FindPropertyRelative("_lines");
                lines.arraySize = pages[i].Lines.Length;
                for (int k = 0; k < pages[i].Lines.Length; k++)
                {
                    lines.GetArrayElementAtIndex(k).stringValue = pages[i].Lines[k];
                }
            }

            table.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite Sprite(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{SpriteRoot}/{name}.png") ?? throw new FileNotFoundException(name);
        }

        private static void SetClips(SerializedProperty property, string[] names)
        {
            property.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioRoot}/{names[i]}.ogg") ?? throw new FileNotFoundException(names[i]);
            }
        }

        private static T LoadOrCreate<T>(string name) where T : ScriptableObject
        {
            string path = $"{DataRoot}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}

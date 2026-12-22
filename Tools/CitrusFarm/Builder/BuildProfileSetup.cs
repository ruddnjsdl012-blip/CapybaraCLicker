// 웹 빌드 프로필에 귤 왕국의 두 씬과 웹 설정을 담는 에디터 스크립트. 프로젝트 전체 설정은 바꾸지 않는다.
namespace CitrusFarm.Builder
{
    using System;
    using System.Reflection;
    using UnityEditor;
    using UnityEditor.Build.Profile;

    public static class BuildProfileSetup
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string ProfilePath = "Assets/Settings/Build Profiles/CitrusFarm Web.asset";

        public static string Run()
        {
            var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(ProfilePath);
            if (profile == null)
            {
                return "중단: 웹 빌드 프로필이 없습니다. unity command build create_profile로 먼저 만드세요.";
            }

            profile.overrideGlobalScenes = true;
            profile.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/00_Scene/CitrusTitleScene.unity", true),
                new EditorBuildSettingsScene("Assets/00_Scene/CitrusFarmScene.unity", true),
            };

            // 이 프로필만의 플레이어 설정을 만든다. 공개된 함수가 없어 내부 함수를 부른다
            Type type = typeof(BuildProfile);
            if (!(bool)type.GetMethod("HasSerializedPlayerSettings", Any).Invoke(profile, null))
            {
                type.GetMethod("CreatePlayerSettingsFromGlobal", Any).Invoke(profile, null);
            }

            var settings = new SerializedObject((UnityEngine.Object)type.GetProperty("playerSettings", Any).GetValue(profile));
            settings.FindProperty("productName").stringValue = "Capybara Citrus Kingdom";
            settings.FindProperty("defaultScreenWidthWeb").intValue = 1280;
            settings.FindProperty("defaultScreenHeightWeb").intValue = 720;

            // 0은 Brotli, 1은 Gzip. 호스팅이 압축 헤더를 보내지 않아도 열리도록 푸는 코드도 함께 넣는다
            settings.FindProperty("webGLCompressionFormat").intValue = 1;
            settings.FindProperty("webGLDecompressionFallback").boolValue = true;
            settings.ApplyModifiedPropertiesWithoutUndo();
            type.GetMethod("SerializePlayerSettings", Any).Invoke(profile, null);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
            return "빌드 프로필 완료";
        }
    }
}

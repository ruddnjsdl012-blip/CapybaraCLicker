using CitrusFarm.Domain;
using DG.Tweening;
using UnityEngine;

namespace CitrusFarm
{
    // 이야기의 장에 맞춰 배경, 날씨, 음악을 바꾸는 클래스.
    public class FarmScenery : MonoBehaviour
    {
        private const float FadeSeconds = 1.5f;

        [Header("배경 (시듦, 초록, 겨울, 황금 순서)")]
        [SerializeField] private SpriteRenderer[] _backgrounds;

        [Header("장마다 보이는 것")]
        [SerializeField] private GameObject _witheredTree;
        [SerializeField] private GameObject _crown;
        [SerializeField] private ParticleSystem _snow;
        [SerializeField] private ParticleSystem _sparkles;

        private int _current = -1;

        private void Start()
        {
            // 지금 장의 모습으로 바로 맞춘 뒤, 바뀔 때마다 서서히 바꾼다.
            Refresh(0f);
            StoryManager.Instance.OnChapterStarted += HandleChapterStarted;
            StoryManager.Instance.OnColdChanged += HandleColdChanged;
            BuildingManager.Instance.OnChanged += HandleBuildingChanged;
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.OnChapterStarted -= HandleChapterStarted;
                StoryManager.Instance.OnColdChanged -= HandleColdChanged;
            }

            if (BuildingManager.Instance != null)
            {
                BuildingManager.Instance.OnChanged -= HandleBuildingChanged;
            }

            // 남은 페이드를 끊는다.
            DOTween.Kill(this);
        }

        private void HandleChapterStarted(Chapter chapter)
        {
            // 새 장의 배경으로 바꾼다.
            Refresh(FadeSeconds);
        }

        private void HandleColdChanged()
        {
            // 한파가 시작되거나 끝났을 때만 실제로 바뀐다.
            Refresh(FadeSeconds);
        }

        private void HandleBuildingChanged(IReadOnlyBuilding building)
        {
            // 귤나무를 심으면 시든 나무가 사라진다.
            _witheredTree.SetActive(BuildingManager.Instance.GetCount("tree") == 0);
        }

        private void Refresh(float seconds)
        {
            // 한파가 가장 먼저고, 그다음은 장에 따라 정한다.
            StoryManager story = StoryManager.Instance;
            bool isCold = story.ColdWave.IsActive;
            int next = isCold ? 2 : story.Current >= Chapter.WorldTree ? 3 : story.Current >= Chapter.GreenAgain ? 1 : 0;
            _crown.SetActive(story.Current == Chapter.Kingdom);
            HandleBuildingChanged(null);
            if (next == _current)
            {
                return;
            }

            // 새 배경은 켜고 나머지는 끄되, 정한 시간 동안 섞는다.
            _current = next;
            DOTween.Kill(this);
            for (int i = 0; i < _backgrounds.Length; i++)
            {
                SpriteRenderer background = _backgrounds[i];
                float target = i == next ? 1f : 0f;
                DOTween.ToAlpha(() => background.color, color => background.color = color, target, seconds).SetTarget(this);
            }

            // 날씨와 음악도 장에 맞춘다.
            SetPlaying(_snow, isCold);
            SetPlaying(_sparkles, next == 3);
            AudioManager.Instance.PlayMusic(isCold ? MusicId.Winter : next == 3 ? MusicId.Ending : MusicId.Farm);
        }

        private static void SetPlaying(ParticleSystem particle, bool isPlaying)
        {
            // 이미 나온 입자는 자연스럽게 사라지게 둔다.
            if (isPlaying)
            {
                particle.Play();
            }
            else
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}

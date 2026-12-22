using DG.Tweening;
using UnityEngine;

namespace CitrusFarm
{
    // 배경 음악과 효과음을 틀고 음량을 기억하는 싱글톤. 씬이 바뀌어도 남는다.
    public class AudioManager : SingletonBehaviour<AudioManager>
    {
        private const string MusicVolumeKey = "CitrusFarm.MusicVolume";
        private const string SoundVolumeKey = "CitrusFarm.SoundVolume";
        private const float FadeSeconds = 0.6f;

        [SerializeField] private SoundTableSO _soundTable;
        [SerializeField] private AudioSource _musicSource;

        // 같은 순간에 겹쳐 나는 효과음을 돌아가며 맡는 스피커.
        [SerializeField] private AudioSource[] _soundSources;

        private int _nextSource;

        public float MusicVolume { get; private set; }

        public float SoundVolume { get; private set; }

        protected override void OnAwake()
        {
            // 씬이 바뀌어도 음악이 끊기지 않게 남기고 저장한 음량을 읽는다.
            DontDestroyOnLoad(gameObject);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.6f);
            SoundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, 0.8f);
        }

        public void Play(SoundId id, float pitchRange = 0f, float volume = 1f)
        {
            // 다음 차례의 스피커를 고른다.
            AudioClip clip = _soundTable.Get(id);
            if (clip == null || SoundVolume <= 0f)
            {
                return;
            }

            AudioSource source = _soundSources[_nextSource];
            _nextSource = (_nextSource + 1) % _soundSources.Length;

            // 자주 나는 소리는 높이를 조금씩 바꿔 지루하지 않게 한다.
            source.pitch = 1f + Random.Range(-pitchRange, pitchRange);
            source.volume = SoundVolume * volume;
            source.clip = clip;
            source.Play();
        }

        public void PlayMusic(MusicId id)
        {
            // 이미 틀고 있는 음악이면 그대로 둔다.
            AudioClip clip = _soundTable.Get(id);
            if (_musicSource.clip == clip && _musicSource.isPlaying)
            {
                return;
            }

            // 지금 음악을 줄인 뒤 새 음악을 키운다.
            DOTween.Kill(_musicSource);
            float outSeconds = _musicSource.isPlaying ? FadeSeconds : 0f;
            DOTween.Sequence().SetTarget(_musicSource).SetUpdate(true)
                .Append(DOTween.To(() => _musicSource.volume, value => _musicSource.volume = value, 0f, outSeconds))
                .AppendCallback(() =>
                {
                    _musicSource.clip = clip;
                    _musicSource.Play();
                })
                .Append(DOTween.To(() => _musicSource.volume, value => _musicSource.volume = value, MusicVolume, FadeSeconds));
        }

        public void SetMusicVolume(float volume)
        {
            // 줄이거나 키우던 중이면 멈추고 바로 바꾼다.
            DOTween.Kill(_musicSource, true);
            MusicVolume = Mathf.Clamp01(volume);
            _musicSource.volume = MusicVolume;
            PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        }

        public void SetSoundVolume(float volume)
        {
            // 다음 효과음부터 새 음량을 쓴다.
            SoundVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(SoundVolumeKey, SoundVolume);
        }

        protected override void OnDestroyed()
        {
            // 남은 페이드를 끊는다.
            DOTween.Kill(_musicSource);
        }
    }
}

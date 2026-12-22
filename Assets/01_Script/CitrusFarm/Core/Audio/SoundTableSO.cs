using UnityEngine;

namespace CitrusFarm
{
    // 효과음과 배경 음악 파일을 이름 순서대로 담는 에셋.
    [CreateAssetMenu(fileName = "SoundTable", menuName = "CitrusFarm/Sound Table")]
    public class SoundTableSO : ScriptableObject
    {
        [Header("SoundId 순서")]
        [SerializeField] private AudioClip[] _sounds;

        [Header("MusicId 순서")]
        [SerializeField] private AudioClip[] _musics;

        public AudioClip Get(SoundId id)
        {
            // 칸이 모자라면 소리를 내지 않는다.
            return (int)id < _sounds.Length ? _sounds[(int)id] : null;
        }

        public AudioClip Get(MusicId id)
        {
            // 칸이 모자라면 음악을 틀지 않는다.
            return (int)id < _musics.Length ? _musics[(int)id] : null;
        }
    }
}

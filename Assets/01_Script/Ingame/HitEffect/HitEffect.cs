using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리에서 파티클을 한 번 터뜨리고, 다 끝나면 풀로 돌아가는 타격 이펙트.
[RequireComponent(typeof(ParticleSystem))]
public class HitEffect : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private IObjectPool<HitEffect> _pool;

    private void Awake()
    {
        // 파티클을 찾고, 다 끝났을 때 OnParticleSystemStopped가 불리게 한다.
        _particleSystem = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = _particleSystem.main;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void SetPool(IObjectPool<HitEffect> pool)
    {
        // 다 끝났을 때 돌아갈 풀을 기억해 둔다.
        _pool = pool;
    }

    public void Play(Vector2 position)
    {
        // 맞은 자리로 옮기고 처음부터 다시 터뜨린다.
        transform.position = position;
        _particleSystem.Play();
    }

    private void OnParticleSystemStopped()
    {
        // 풀이 있으면 돌려보내고, 없으면 오브젝트를 지운다.
        if (_pool != null)
        {
            _pool.Release(this);
            return;
        }

        Destroy(gameObject);
    }
}

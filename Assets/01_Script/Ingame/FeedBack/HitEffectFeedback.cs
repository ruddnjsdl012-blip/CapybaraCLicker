using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리에 타격 이펙트(HitEffect)를 풀에서 꺼내 터뜨리는 연출 컴포넌트.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private HitEffect _hitEffectPrefab;

    [Header("풀")]
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 30;

    private IObjectPool<HitEffect> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_hitEffectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: HitEffect 프리팹이 연결되지 않았다.", this);
            return;
        }

        // 이펙트를 만들어 두고, 꺼낼 때 켜고 돌려받을 때 끄는 풀을 만든다.
        _pool = new ObjectPool<HitEffect>(
            createFunc: () =>
            {
                HitEffect hitEffect = Instantiate(_hitEffectPrefab);
                hitEffect.SetPool(_pool);
                return hitEffect;
            },
            actionOnGet: hitEffect => hitEffect.gameObject.SetActive(true),
            actionOnRelease: hitEffect => hitEffect.gameObject.SetActive(false),
            actionOnDestroy: hitEffect => Destroy(hitEffect.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_hitEffectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: HitEffect 프리팹이 없어 이펙트를 띄우지 못했다.", this);
            return;
        }

        // 풀에서 이펙트를 꺼내 맞은 자리에서 터뜨린다.
        HitEffect hitEffect = _pool.Get();
        hitEffect.Play(clickInfo.HitPosition);
    }
}

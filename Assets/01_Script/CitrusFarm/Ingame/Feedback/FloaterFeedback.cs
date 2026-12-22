using UnityEngine;
using UnityEngine.Pool;

namespace CitrusFarm
{
    // 딴 양을 적은 숫자를 풀에서 꺼내 띄우는 연출.
    public class FloaterFeedback : MonoBehaviour, IFeedback
    {
        [Header("참조")]
        [SerializeField] private Floater _prefab;

        [Header("위치 흩뿌리기")]
        [SerializeField] private Vector2 _spread = new Vector2(0.5f, 0.2f);

        [Header("풀")]
        [SerializeField] private int _capacity = 16;
        [SerializeField] private int _maxSize = 40;

        private ObjectPool<Floater> _pool;

        private void Awake()
        {
            // 꺼낼 때 켜고 돌려받을 때 끄는 풀을 만든다.
            _pool = new ObjectPool<Floater>(
                createFunc: CreateFloater,
                actionOnGet: floater => floater.gameObject.SetActive(true),
                actionOnRelease: floater => floater.gameObject.SetActive(false),
                actionOnDestroy: floater => Destroy(floater.gameObject),
                collectionCheck: false,
                defaultCapacity: _capacity,
                maxSize: _maxSize);
        }

        public void Play(HarvestInfo info)
        {
            // 누른 자리에서 조금 흩어진 곳에 띄운다.
            Vector2 offset = new Vector2(Random.Range(-_spread.x, _spread.x), Random.Range(0f, _spread.y));
            _pool.Get().Show(info.Amount, info.Position + offset, info.IsPowerful);
        }

        private Floater CreateFloater()
        {
            // 돌아갈 풀을 알려 주며 만든다.
            Floater floater = Instantiate(_prefab);
            floater.SetPool(_pool);
            return floater;
        }
    }
}

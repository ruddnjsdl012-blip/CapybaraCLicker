using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace CitrusFarm
{
    // 위로 떠오르며 흐려지는 숫자. 끝나면 풀로 돌아간다.
    public class Floater : MonoBehaviour
    {
        [Header("참조")]
        [SerializeField] private TextMeshPro _text;

        [Header("연출")]
        [SerializeField] private float _duration = 0.9f;
        [SerializeField] private float _riseDistance = 1.5f;
        [SerializeField] private float _popSeconds = 0.12f;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _powerfulColor = new Color(1f, 0.85f, 0.2f);

        // 글자를 새로 만들지 않도록 배열에 바로 적는다.
        private readonly char[] _buffer = new char[NumberFormatter.BufferSize + 1];

        private IObjectPool<Floater> _pool;
        private Vector3 _start;
        private Color _color;
        private float _scale;
        private float _elapsed;

        public void SetPool(IObjectPool<Floater> pool)
        {
            // 끝났을 때 돌아갈 풀을 기억한다.
            _pool = pool;
        }

        public void Show(double amount, Vector2 position, bool isPowerful)
        {
            // 「+숫자」를 적는다.
            _buffer[0] = '+';
            int length = NumberFormatter.Write(amount, _buffer, true, 1);
            _text.SetCharArray(_buffer, 0, length);

            // 시작 상태로 맞춘다.
            _start = position;
            _color = isPowerful ? _powerfulColor : _normalColor;
            _scale = isPowerful ? 1.45f : 1f;
            _elapsed = 0f;
            Apply(0f);
        }

        private void Update()
        {
            // Tween 대신 직접 움직여 누를 때마다 생기던 가비지를 없앴다.
            _elapsed += Time.deltaTime;
            if (_elapsed >= _duration)
            {
                _pool.Release(this);
                return;
            }

            Apply(_elapsed / _duration);
        }

        private void Apply(float ratio)
        {
            // 빠르게 떠올랐다가 느려지고, 뒤쪽 절반에서 흐려진다.
            float rise = 1f - (1f - ratio) * (1f - ratio);
            transform.position = _start + Vector3.up * (_riseDistance * rise);
            transform.localScale = Vector3.one * (_scale * Mathf.Lerp(0.5f, 1f, _elapsed / _popSeconds));
            _color.a = Mathf.Clamp01((1f - ratio) * 2f);
            _text.color = _color;
        }
    }
}

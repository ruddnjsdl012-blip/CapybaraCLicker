using UnityEngine;

namespace CitrusFarm
{
    // 구름과 비행선이 제자리에서 둥실둥실 떠 있게 하는 클래스.
    public class FloatingMotion : MonoBehaviour
    {
        [SerializeField] private Vector2 _distance = new Vector2(0.2f, 0.15f);
        [SerializeField] private float _speed = 0.8f;

        private Vector3 _origin;
        private float _phase;

        private void Awake()
        {
            // 처음 자리를 기억하고, 여럿이 똑같이 움직이지 않게 시작을 어긋나게 한다.
            _origin = transform.localPosition;
            _phase = Mathf.Abs(_origin.x * 1.7f + _origin.y);
        }

        private void Update()
        {
            // 가로와 세로를 다른 빠르기로 흔든다.
            float time = Time.time * _speed + _phase;
            transform.localPosition = _origin + new Vector3(Mathf.Sin(time * 0.6f) * _distance.x, Mathf.Sin(time) * _distance.y, 0f);
        }
    }
}

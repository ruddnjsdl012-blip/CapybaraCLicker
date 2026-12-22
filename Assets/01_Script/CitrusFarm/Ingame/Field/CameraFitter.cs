using UnityEngine;

namespace CitrusFarm
{
    // 화면 비율이 16:9가 아니어도 농장이 잘리지 않게 카메라 크기를 맞추는 클래스.
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [SerializeField] private float _halfHeight = 5.4f;
        [SerializeField] private float _halfWidth = 9.6f;

        private Camera _camera;
        private float _aspect;

        private void Awake()
        {
            // 같은 오브젝트의 카메라를 찾아 둔다.
            _camera = GetComponent<Camera>();
        }

        private void Update()
        {
            // 창 크기가 바뀌었을 때만 다시 맞춘다.
            if (Mathf.Approximately(_aspect, _camera.aspect))
            {
                return;
            }

            // 세로로 긴 화면이면 가로가 모두 보일 때까지 멀어진다.
            _aspect = _camera.aspect;
            _camera.orthographicSize = Mathf.Max(_halfHeight, _halfWidth / _aspect);
        }
    }
}

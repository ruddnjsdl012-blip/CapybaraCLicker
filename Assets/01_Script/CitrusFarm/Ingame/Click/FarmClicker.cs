using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace CitrusFarm
{
    // 화면을 누른 자리에서 누를 수 있는 것을 찾아 알려 주는 클래스.
    public class FarmClicker : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();
        private PointerEventData _pointerEvent;

        private void Update()
        {
            // 포인터가 없거나 이번 프레임에 누르지 않았으면 끝낸다.
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }

            // UI가 받는 입력은 뒤에 있는 카피바라로 보내지 않는다.
            Vector2 screenPosition = pointer.position.ReadValue();
            if (IsPointerOverUI(screenPosition))
            {
                return;
            }

            // 누른 자리의 Collider2D를 찾는다. 겹쳐 있으면 z가 작은 쪽이 먼저다.
            Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);
            Collider2D hit = Physics2D.OverlapPoint(worldPosition);
            if (hit != null && hit.TryGetComponent(out IClickTarget target))
            {
                target.Click(worldPosition);
            }
        }

        private bool IsPointerOverUI(Vector2 screenPosition)
        {
            // 이전 포인터 상태 대신 이번 누름의 좌표를 검사한다.
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            _pointerEvent ??= new PointerEventData(eventSystem);
            _pointerEvent.position = screenPosition;
            eventSystem.RaycastAll(_pointerEvent, _uiHits);
            return _uiHits.Count > 0;
        }
    }
}

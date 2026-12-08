using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 화면을 누른 자리의 카피바라를 찾아 때리는 클래스.
public class Clicker : MonoBehaviour
{
    private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();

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

        // 누른 화면 좌표를 월드 좌표로 바꾼다.
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리의 Collider2D를 찾는다.
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Capybara가 붙어 있으면 클릭 파워와 누른 자리를 담아 손 클릭으로 때린다.
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            ClickInfo clickInfo = new ClickInfo(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
            capybara.Hit(clickInfo);
        }
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        // EventSystem의 이전 포인터 상태 대신 이번 누름의 좌표를 검사한다.
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        // Collider에 대한 레이캐스트 결과는 UI로 세지 않는다.
        var pointerEvent = new PointerEventData(eventSystem) { position = screenPosition };
        eventSystem.RaycastAll(pointerEvent, _uiHits);
        foreach (RaycastResult hit in _uiHits)
        {
            if (hit.module is GraphicRaycaster)
            {
                return true;
            }
        }

        return false;
    }
}

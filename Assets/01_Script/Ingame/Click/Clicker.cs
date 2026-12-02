using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 눌렀다 뗀 위치에 있는 카피바라를 때리는 클래스
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 클릭 입력을 처리한다
        HandleClick();
    }

    private void HandleClick()
    {
        // 이번 프레임에 누름을 떼지 않았으면 무시한다
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 스크린 좌표계를 월드 좌표계로
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 콜라이더 감지
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(1);
        }
    }
}

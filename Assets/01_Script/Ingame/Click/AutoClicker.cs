using System.Collections;
using UnityEngine;

// 일정한 간격으로 카피바라를 자동으로 때리는 오리 클래스.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private IEnumerator Start()
    {
        // 씬에서 카피바라를 한 번 찾는다.
        Capybara capybara = FindAnyObjectByType<Capybara>();

        // 카피바라가 없으면 아무것도 하지 않는다.
        if (capybara == null)
        {
            yield break;
        }

        // 간격마다 대미지 1로 때리기를 계속 되풀이한다.
        while (true)
        {
            yield return new WaitForSeconds(_interval);
            capybara.Hit(1);
        }
    }
}

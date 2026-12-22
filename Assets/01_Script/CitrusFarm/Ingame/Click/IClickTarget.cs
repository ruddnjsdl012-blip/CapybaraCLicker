using UnityEngine;

namespace CitrusFarm
{
    // 화면에서 누를 수 있는 것이 지키는 약속. FarmClicker는 무엇을 눌렀는지 몰라도 된다.
    public interface IClickTarget
    {
        void Click(Vector2 worldPosition);
    }
}

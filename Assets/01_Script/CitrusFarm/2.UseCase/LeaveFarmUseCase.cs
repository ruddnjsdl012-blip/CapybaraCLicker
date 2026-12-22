using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace CitrusFarm
{
    // 로그아웃하고 처음 화면으로 돌아가는 일을 맡는 유스케이스. 저장은 부르는 쪽이 먼저 한다.
    public class LeaveFarmUseCase
    {
        public async UniTask ExecuteAsync(UI_SceneFader fader)
        {
            // 화면을 가린 뒤 계정과 받은 데이터를 비운다.
            await fader.FadeOutAsync();
            FarmSession.Instance.LogOut();
            SceneManager.LoadScene(SceneNames.Title);
        }
    }
}

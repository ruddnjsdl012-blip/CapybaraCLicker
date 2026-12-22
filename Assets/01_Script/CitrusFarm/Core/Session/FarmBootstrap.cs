using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CitrusFarm
{
    // 농장 씬의 시작점. 데이터가 준비됐을 때만 매니저를 먼저, 게임과 화면을 그다음에 켠다.
    public class FarmBootstrap : MonoBehaviour
    {
        [SerializeField] private GameObject _managerRoot;

        // 매니저의 준비가 끝난 뒤 켜는 묶음.
        [SerializeField] private GameObject[] _sceneRoots;

        private void Awake()
        {
            // 농장 씬을 바로 열었으면 로그인부터 하도록 돌려보낸다.
            if (FarmSession.Instance == null || !FarmSession.Instance.IsReady)
            {
                enabled = false;
                SceneManager.LoadScene(SceneNames.Title);
                return;
            }

            _managerRoot.SetActive(true);
        }

        private IEnumerator Start()
        {
            // 매니저의 Awake와 Start가 모두 끝나도록 한 프레임 기다린다.
            yield return null;
            foreach (GameObject root in _sceneRoots)
            {
                root.SetActive(true);
            }
        }
    }
}

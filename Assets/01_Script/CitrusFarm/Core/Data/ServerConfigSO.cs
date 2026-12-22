using UnityEngine;

namespace CitrusFarm
{
    // 접속할 게임 서버의 주소를 담는 에셋. 서버를 배포하면 이 에셋의 배포용 주소만 바꾼다.
    [CreateAssetMenu(fileName = "ServerConfig", menuName = "CitrusFarm/Server Config")]
    public class ServerConfigSO : ScriptableObject
    {
        [Header("에디터에서 쓰는 주소")]
        [SerializeField] private string _developmentUrl = "http://127.0.0.1:8100";

        [Header("빌드에서 쓰는 주소 (https)")]
        [SerializeField] private string _releaseUrl = string.Empty;

        public string BaseUrl
        {
            get
            {
                // 에디터에서는 내 컴퓨터의 서버를 쓴다.
                if (Application.isEditor)
                {
                    return _developmentUrl;
                }

                // 배포용 주소를 깜빡하면 원인을 바로 알 수 있게 남긴다.
                if (string.IsNullOrWhiteSpace(_releaseUrl))
                {
                    Debug.LogError("ServerConfig: 배포용 서버 주소가 비어 있어 개발용 주소를 씁니다.", this);
                    return _developmentUrl;
                }

                return _releaseUrl;
            }
        }
    }
}

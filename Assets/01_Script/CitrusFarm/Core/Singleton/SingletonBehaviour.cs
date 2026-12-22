using UnityEngine;

namespace CitrusFarm
{
    // 씬에 하나만 두는 매니저가 상속하는 싱글톤 공통 클래스.
    public abstract class SingletonBehaviour<T> : MonoBehaviour
        where T : SingletonBehaviour<T>
    {
        public static T Instance { get; private set; }

        private void Awake()
        {
            // 이미 다른 인스턴스가 있으면 자기 오브젝트를 파괴하고 끝낸다.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            // 자신을 등록하고 상속한 클래스의 초기화를 부른다.
            Instance = (T)this;
            OnAwake();
        }

        private void OnDestroy()
        {
            // 중복으로 파괴되는 오브젝트는 정리할 것이 없다.
            if (Instance != this)
            {
                return;
            }

            // 상속한 클래스의 정리를 부르고 등록을 비운다.
            OnDestroyed();
            Instance = null;
        }

        // 상속한 클래스가 Awake 대신 초기화를 넣는 자리.
        protected virtual void OnAwake()
        {
        }

        // 상속한 클래스가 OnDestroy 대신 정리를 넣는 자리.
        protected virtual void OnDestroyed()
        {
        }
    }
}

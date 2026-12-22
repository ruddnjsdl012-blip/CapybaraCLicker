using UnityEngine;

namespace CitrusFarm
{
    // 누른 자리에서 귤과 나뭇잎이 튀는 연출. 파티클 하나를 옮겨 가며 써서 새로 만들지 않는다.
    public class FruitFeedback : MonoBehaviour, IFeedback
    {
        [SerializeField] private ParticleSystem[] _particles;
        [SerializeField] private int _count = 3;
        [SerializeField] private int _powerfulCount = 9;

        public void Play(HarvestInfo info)
        {
            // 누른 자리로 옮긴 뒤 정한 수만큼 뿜는다.
            foreach (ParticleSystem particle in _particles)
            {
                particle.transform.position = info.Position;
                particle.Emit(info.IsPowerful ? _powerfulCount : _count);
            }
        }
    }
}

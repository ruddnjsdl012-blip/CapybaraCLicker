using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 건물이 바뀔 때마다 맞는 자리의 그림을 고치는 클래스.
    public class FarmField : MonoBehaviour
    {
        [SerializeField] private FarmPlot[] _plots;

        // 건물을 지을 때 먼지처럼 튀는 파티클.
        [SerializeField] private ParticleSystem _buildParticle;

        private void Start()
        {
            // 저장된 농장의 모습으로 한 번 맞춘다.
            foreach (FarmPlot plot in _plots)
            {
                plot.Show(BuildingManager.Instance.GetCount(plot.BuildingId), false);
            }

            BuildingManager.Instance.OnChanged += HandleChanged;
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (BuildingManager.Instance != null)
            {
                BuildingManager.Instance.OnChanged -= HandleChanged;
            }
        }

        private void HandleChanged(IReadOnlyBuilding building)
        {
            // 바뀐 건물의 자리만 고친다.
            foreach (FarmPlot plot in _plots)
            {
                if (plot.BuildingId != building.Spec.Id)
                {
                    continue;
                }

                plot.Show(building.Count, true);
                if (building.Count > 0)
                {
                    _buildParticle.transform.position = plot.transform.position;
                    _buildParticle.Emit(8);
                }
            }
        }
    }
}

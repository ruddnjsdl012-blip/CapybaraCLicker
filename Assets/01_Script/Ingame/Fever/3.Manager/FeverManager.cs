using System;
using UnityEngine;

// 피버 상태를 초기화하고 충전이나 남은 시간이 바뀌면 화면에 알린다.
public sealed class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specTable;

    private Fever _fever;

    public IReadOnlyFever Fever => _fever;
    public event Action OnFeverChanged;

    protected override void OnAwake()
    {
        // 씬에 연결된 기획 값으로 초기 상태를 만든다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("FeverSpecSO가 연결되지 않았습니다.");
        }

        _fever = new Fever(_specTable.Spec);
    }

    private void Update()
    {
        // 프레임이 흐른 만큼 피버 상태를 갱신하고 변경을 알린다.
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke();
        }
    }

    public bool TryCharge()
    {
        // 충전량이 그대로이면 알리지 않는다.
        if (!_fever.TryCharge())
        {
            return false;
        }

        // 충전량이 바뀌면 화면에 알린다.
        OnFeverChanged?.Invoke();
        return true;
    }
}

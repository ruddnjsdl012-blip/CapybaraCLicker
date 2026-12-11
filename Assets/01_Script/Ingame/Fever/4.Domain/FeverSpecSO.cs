using UnityEngine;

// 피버에 사용할 기획 값을 에셋에서 제공한다.
[CreateAssetMenu(menuName = "Capybara Clicker/Fever Spec")]
public sealed class FeverSpecSO : ScriptableObject
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _durationSeconds;
    [SerializeField] private float _damageMultiplier;

    public FeverSpec Spec => new FeverSpec(_requiredClicks, _durationSeconds, _damageMultiplier);
}

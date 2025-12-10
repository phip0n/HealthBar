using UnityEngine;

public class DamageButton : ButtonScript
{
    [SerializeField] private Health _health;
    [SerializeField] private int _damage;

    protected override void HandleClick()
    {
        _health.TakeDamage(_damage);
    }
}

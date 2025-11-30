using UnityEngine;

public class DamageButton : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private int _damage;

    public void Damage()
    {
        _health.TakeDamage(_damage);
    }
}

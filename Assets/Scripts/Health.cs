using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth;

    public int HealthPoints { get; private set; }
    public int MaxHealth => _maxHealth;

    public event Action HealthChanged;

    private void Awake()
    {
        HealthPoints = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        HealthPoints -= damage;
        HealthPoints = Mathf.Clamp(HealthPoints, 0, _maxHealth);
        HealthChanged?.Invoke();
    }

    public void TakeHeal(int heal)
    {
        if (heal <= 0)
            return;

        HealthPoints += heal;
        HealthPoints = Mathf.Clamp(HealthPoints, 0, _maxHealth);
        HealthChanged?.Invoke();
    }
}

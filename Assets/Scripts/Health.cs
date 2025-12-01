using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private HealthDisplay[] _displays;
    [SerializeField] private int _maxHealth;

    private int _health;

    private void Awake()
    {
        _health = _maxHealth;
        foreach (var display in _displays)
        {
            display.Init(_health, _maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage > 0)
        {
            _health -= damage;

            if (_health < 0)
                _health = 0;

            Display();
        }
    }

    public void TakeHeal(int heal)
    {
        if (heal > 0)
        {
            _health += heal;

            if (_health > _maxHealth)
                _health = _maxHealth;

            Display();
        }
    }

    private void Display()
    {
        foreach (var display in _displays)
        {
            display.Display(_health, _maxHealth);
        }
    }
}

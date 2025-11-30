using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private TextDisplay _text;
    [SerializeField] private SliderDisplay _slider;

    private int _health;

    private void Awake()
    {
        _health = _maxHealth;
        _slider.Init(_maxHealth);
        Display();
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
        _slider.Display(_health, _maxHealth);
        _text.Display(_health, _maxHealth);
    }
}

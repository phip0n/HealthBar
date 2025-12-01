using UnityEngine;
using UnityEngine.UI;

[RequireComponent (typeof(Slider))]
public class SliderDisplay : HealthDisplay
{
    protected Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }

    public override void Init(int health, int maxHealth)
    {
        Display(health, maxHealth);
    }

    public override void Display(int health, int maxHealth)
    {
        _slider.maxValue = maxHealth;
        _slider.value = health;
    }
}

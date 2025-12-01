using UnityEngine;

public class SmoothSliderDisplay : SliderDisplay
{
    [SerializeField] private float _changeSpeed = 1;
    private float _value;
    private float _displayedValue;

    private void Update()
    {
        _displayedValue = Mathf.MoveTowards(_displayedValue, _value, _changeSpeed * Time.deltaTime);
        _slider.value = _displayedValue;
    }

    public override void Init(int health, int maxHealth)
    {
        _slider.maxValue = maxHealth;
        _value = health;
        _displayedValue = health;
        _slider.value = _displayedValue;
    }

    public override void Display(int health, int maxHealth)
    {
        _slider.maxValue = maxHealth;
        _value = health;
    }
}
using UnityEngine;
using UnityEngine.UI;

[RequireComponent (typeof(Slider))]
public class SliderDisplay : MonoBehaviour
{
    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }

    public void Init(int maxHealth)
    {
        _slider.maxValue = maxHealth;
    }

    public void Display(int health, int maxHealth)
    {
        _slider.value = health;
    }
}

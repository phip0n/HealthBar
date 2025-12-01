using TMPro;
using UnityEngine;

[RequireComponent (typeof(TextMeshProUGUI))]
public class TextDisplay : HealthDisplay
{
    private TextMeshProUGUI _textMeshPro;

    private void Awake()
    {
        _textMeshPro = GetComponent<TextMeshProUGUI>();
    }

    public override void Init(int health, int maxHealth)
    {
        Display(health, maxHealth);
    }

    public override void Display(int health, int maxHealth)
    {
        _textMeshPro.text = $"{health} / {maxHealth}";
    }
}
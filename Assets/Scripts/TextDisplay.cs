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

    private void Start()
    {
        Display();
    }

    protected override void Display()
    {
        _textMeshPro.text = $"{_health.HealthPoints} / {_health.MaxHealth}";
    }
}
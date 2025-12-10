using UnityEngine;

public class HealButton : ButtonScript
{
    [SerializeField] private Health _health;
    [SerializeField] private int _heal;

    protected override void HandleClick()
    {
        _health.TakeHeal(_heal);
    }
}

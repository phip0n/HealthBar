using UnityEngine;

public class HealButton : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private int _heal;

    public void Heal()
    {
        _health.TakeHeal(_heal);
    }
}

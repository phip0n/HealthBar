using UnityEngine;

public abstract class HealthDisplay : MonoBehaviour
{
    abstract public void Init(int health, int maxHealth);

    abstract public void Display(int health, int maxHealth);
}

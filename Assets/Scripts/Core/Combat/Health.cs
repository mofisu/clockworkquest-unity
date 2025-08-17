// Assets/Scripts/Combat/Health.cs
// Why: Centralize death/respawn logic.
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHP = 1;
    public UnityEvent onDeath;

    int _hp;

    void Awake() { _hp = maxHP; }

    public void Damage(int amount)
    {
        _hp -= amount;
        if (_hp <= 0)
        {
            onDeath?.Invoke();
        }
    }

    public void ResetHP() { _hp = maxHP; }
}
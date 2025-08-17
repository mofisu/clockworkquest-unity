// Assets/Scripts/Combat/DamageDealer.cs
// Why: Generic spikes/enemy hitboxes.
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public int amount = 1;
    public bool isTrigger = true;

    void OnEnable()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = isTrigger;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var hp = other.GetComponent<Health>();
        if (hp) hp.Damage(amount);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (isTrigger) return;
        var hp = c.collider.GetComponent<Health>();
        if (hp) hp.Damage(amount);
    }
}
// Assets/Scripts/World/Killzone.cs
// Why: Consistent fail-state handling.
using UnityEngine;

public class Killzone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameFlow.Instance.RespawnPlayer();
    }
}
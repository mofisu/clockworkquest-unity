using UnityEngine;
public class HazardKillzone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.RespawnPlayer();
    }
}
using UnityEngine;

public class CollectibleCoin : MonoBehaviour
{
    public int value = 1;
    public AudioClip pickupSfx;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.AddScore(value);
        if (pickupSfx) AudioSource.PlayClipAtPoint(pickupSfx, transform.position);
        Destroy(gameObject);
    }
}
// Assets/Scripts/World/LevelGoal.cs
// Why: Simple level completion trigger.
using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameFlow.Instance.CompleteLevel();
    }
}
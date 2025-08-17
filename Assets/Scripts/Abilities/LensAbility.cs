using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/ElenchusLens")]
public class LensAbility : Ability
{
    public LayerMask toggleMask; // objects with TogglePlatformGroup

    protected override bool OnActivate(GameObject owner)
    {
        Vector2 pos = owner.transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 8f, toggleMask);
        foreach (var h in hits)
        {
            var t = h.GetComponent<TogglePlatformGroup>();
            if (t) t.Toggle();
        }
        return true;
    }
}
using UnityEngine;

public class AbilityRunner : MonoBehaviour
{
    public Ability[] abilities;

    void Update()
    {
        float dt = Time.deltaTime;
        if (abilities == null) return;
        foreach (var a in abilities)
        {
            if (!a) continue;
            a.Tick(dt);
            if (a.activationKey != KeyCode.None && Input.GetKeyDown(a.activationKey))
                a.TryActivate(gameObject);
        }
    }
}
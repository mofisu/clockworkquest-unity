using UnityEngine;

public class AbilityRunner : MonoBehaviour
{
    public Ability[] abilities; // drag ScriptableObject abilities here

    void Update()
    {
        if (abilities == null) return;
        float dt = Time.deltaTime;
        for (int i = 0; i < abilities.Length; i++)
        {
            var a = abilities[i];
            if (!a) continue;
            a.Tick(dt);
            if (a.activationKey != KeyCode.None && Input.GetKeyDown(a.activationKey))
                a.TryActivate(gameObject);
        }
    }
}

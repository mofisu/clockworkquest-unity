// Assets/Scripts/Framework/Ability.cs
// Base pluggable ability (ScriptableObject) — contract in Framework
using UnityEngine;

public abstract class Ability : ScriptableObject
{
    [TextArea] public string description;
    public KeyCode activationKey = KeyCode.None;
    public float cooldown = 0f;

    float _cooldownTimer;

    public bool CanActivate() => _cooldownTimer <= 0f && OnCanActivate();
    public void Tick(float dt) => _cooldownTimer = Mathf.Max(0f, _cooldownTimer - dt);

    public void TryActivate(GameObject owner)
    {
        if (!CanActivate()) return;
        if (OnActivate(owner)) _cooldownTimer = cooldown;
    }

    protected virtual bool OnCanActivate() => true;
    protected abstract bool OnActivate(GameObject owner);
}
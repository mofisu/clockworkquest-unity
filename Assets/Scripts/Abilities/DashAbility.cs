using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashAbility : Ability
{
    public float dashSpeed = 20f;
    public float dashTime = 0.12f;
    public AnimationCurve speedCurve = AnimationCurve.EaseInOut(0,1,1,1);

    protected override bool OnActivate(GameObject owner)
    {
        var motor = owner.GetComponent<PlayerMotor2D>();
        if (!motor || motor.IsDashing) return false;
        motor.StartDash(dashSpeed, dashTime, speedCurve);
        return true;
    }
}
using Unity.VisualScripting;
using UnityEngine;

public class SpeedBuff : BuffSkill
{
    private float speedMultiplier;

    public SpeedBuff(float multiplier, float duration)
    {
        skillName = "Speed Buff";
        speedMultiplier = multiplier;
        Duration = duration;
        cooldownTime = 10f;
    }

    public override void Activate(Character character)
    {
        base.Activate(character);
    }

    public override void UpdateSkill(Character character)
    {
        base.UpdateSkill(character);
    }

    public override void Deactivate(Character character)
    {
        base.Deactivate(character);
    }

    protected override void OnApply(Character character)
    {
        character.movementSpeed *= speedMultiplier;
        Debug.Log($"{skillName} applied: Speed x{speedMultiplier}");
    }

    protected override void OnUpdate(Character character)
    {
        // ใส่ effect ระหว่าง Buff ได้
    }

    protected override void OnRemove(Character character)
    {
        character.movementSpeed /= speedMultiplier;
        Debug.Log($"{skillName} removed: Speed restored");
    }
}

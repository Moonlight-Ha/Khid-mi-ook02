using UnityEngine;

public class SlowDebuff : BuffSkill
{
   
    private float speedMultiplier;

    public SlowDebuff(float multiplier, float duration)
    {
        skillName = "Slow Debuff";
        speedMultiplier = multiplier;
        Duration = duration;
        cooldownTime = 10f;
    }

    public override void Activate(Character character) => base.Activate(character);
    public override void UpdateSkill(Character character) => base.UpdateSkill(character);
    public override void Deactivate(Character character) => base.Deactivate(character);

    protected override void OnApply(Character character)
    {
        character.movementSpeed *= speedMultiplier;
        Debug.Log($"{skillName} applied: Speed reduced to {character.movementSpeed}");
    }

    protected override void OnUpdate(Character character) { }

    protected override void OnRemove(Character character)
    {
        character.movementSpeed /= speedMultiplier;
        Debug.Log($"{skillName} removed: Speed restored");
    }
}


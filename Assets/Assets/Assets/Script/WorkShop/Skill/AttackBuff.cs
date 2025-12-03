using UnityEngine;

public class AttackBuff : BuffSkill
{
    private float attackMultiplier;

    public AttackBuff(float multiplier, float duration)
    {
        skillName = "Attack Buff";
        attackMultiplier = multiplier;
        Duration = duration;
        this.cooldownTime = 10f;
    }

    public override void Activate(Character character) => base.Activate(character);
    public override void UpdateSkill(Character character) => base.UpdateSkill(character);
    public override void Deactivate(Character character) => base.Deactivate(character);

    protected override void OnApply(Character character)
    {
        character.Damage = Mathf.RoundToInt(character.Damage * attackMultiplier);
        Debug.Log($"{skillName} applied: Damage x{attackMultiplier}");
    }

    protected override void OnUpdate(Character character)
    {
        // effect ขณะ Buff
    }

    protected override void OnRemove(Character character)
    {
        character.Damage = Mathf.RoundToInt(character.Damage / attackMultiplier);
        Debug.Log($"{skillName} removed: Damage restored");
    }
}

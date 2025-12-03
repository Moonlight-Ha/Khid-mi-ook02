using UnityEngine;

public class SelfAttackDebuff : BuffSkill
{
    private float damageMultiplier;

    public SelfAttackDebuff(float multiplier, float duration)
    {
        skillName = "Self Attack Debuff";
        damageMultiplier = multiplier;
        Duration = duration;
        this.cooldownTime = 12f;
    }

    public override void Activate(Character character) => base.Activate(character);
    public override void UpdateSkill(Character character) => base.UpdateSkill(character);
    public override void Deactivate(Character character) => base.Deactivate(character);

    protected override void OnApply(Character character)
    {
        character.Damage = Mathf.RoundToInt(character.Damage * damageMultiplier);
        Debug.Log($"{skillName} applied: Damage reduced to {character.Damage}");
    }

    protected override void OnUpdate(Character character) { }

    protected override void OnRemove(Character character)
    {
        character.Damage = Mathf.RoundToInt(character.Damage / damageMultiplier);
        Debug.Log($"{skillName} removed: Damage restored");
    }
}

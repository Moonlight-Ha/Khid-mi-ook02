using UnityEngine;

public class DefenseDebuff : BuffSkill
{
    private float defenseMultiplier;

    public DefenseDebuff(float multiplier, float duration)
    {
        skillName = "Defense Debuff";
        defenseMultiplier = multiplier; // 0.5 = ลดเหลือ 50%
        Duration = duration;
        this.cooldownTime = 12f;
    }

    public override void Activate(Character character) => base.Activate(character);
    public override void UpdateSkill(Character character) => base.UpdateSkill(character);
    public override void Deactivate(Character character) => base.Deactivate(character);

    protected override void OnApply(Character character)
    {
        character.Defense = Mathf.RoundToInt(character.Defense * defenseMultiplier);
        Debug.Log($"{skillName} applied: Defense reduced to {character.Defense}");
    }

    protected override void OnUpdate(Character character) { }

    protected override void OnRemove(Character character)
    {
        character.Defense = Mathf.RoundToInt(character.Defense / defenseMultiplier);
        Debug.Log($"{skillName} removed: Defense restored");
    }
}

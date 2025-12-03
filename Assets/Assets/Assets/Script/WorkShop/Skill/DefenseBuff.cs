using UnityEngine;

public class DefenseBuff : BuffSkill
{
    private float defenseMultiplier;

    public DefenseBuff(float multiplier, float duration)
    {
        skillName = "Defense Buff";
        defenseMultiplier = multiplier;
        Duration = duration;
        this.cooldownTime = 12f;
    }

    public override void Activate(Character character) => base.Activate(character);
    public override void UpdateSkill(Character character) => base.UpdateSkill(character);
    public override void Deactivate(Character character) => base.Deactivate(character);

    protected override void OnApply(Character character)
    {
        character.Defense = Mathf.RoundToInt(character.Defense * defenseMultiplier);
        Debug.Log($"{skillName} applied: Defense x{defenseMultiplier}");
    }

    protected override void OnUpdate(Character character) { }
    protected override void OnRemove(Character character)
    {
        character.Defense = Mathf.RoundToInt(character.Defense / defenseMultiplier);
        Debug.Log($"{skillName} removed: Defense restored");
    }
}

using UnityEngine;

public abstract class BuffSkill : Skill
{
    public float Duration;

    public override void Activate(Character character)
    {
        OnApply(character);
        timer = Duration;
    }

    public override void UpdateSkill(Character character)
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Deactivate(character);
        }
        else
        {
            OnUpdate(character);
        }
    }

    public override void Deactivate(Character character)
    {
        OnRemove(character);
    }

    protected abstract void OnApply(Character character);
    protected abstract void OnUpdate(Character character);
    protected abstract void OnRemove(Character character);
}

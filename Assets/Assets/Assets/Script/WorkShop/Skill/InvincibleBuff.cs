using UnityEngine;

public class InvincibleBuff : BuffSkill
{
    private Character targetCharacter;

    public InvincibleBuff(float duration)
    {
        this.skillName = "Invincible";
        this.Duration = duration;
        this.cooldownTime = 0f;
    }

    protected override void OnApply(Character character)
    {
        targetCharacter = character;
        // เปิดสถานะกันดาเมจ
        if (targetCharacter != null)
            targetCharacter.isInvincible = true;

        Debug.Log($"{character.Name} is now invincible for {Duration} seconds!");
    }

    protected override void OnUpdate(Character character)
    {
        // ไม่มี action ทุก frame แค่รอจนหมดเวลา
    }

    protected override void OnRemove(Character character)
    {
        if (targetCharacter != null)
            targetCharacter.isInvincible = false;

        Debug.Log($"{character.Name} is no longer invincible.");
    }

    public override void Deactivate(Character character)
    {
        OnRemove(character);
    }   
}

using UnityEngine;

public class Poison : BuffSkill
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int damagePerSecond = 5;

    public Poison(float duration, int damagePerSecond)
    {
        this.skillName = "Poison";
        this.Duration = duration;
        this.damagePerSecond = damagePerSecond;
        this.cooldownTime = 0f; // Debuff ไม่มี cooldown
    }

    protected override void OnApply(Character character)
    {
        Debug.Log($"{character.Name} is poisoned for {Duration} seconds!");
    }

    protected override void OnUpdate(Character character)
    {
        // ลด HP ตาม damagePerSecond * Time.deltaTime
        int damage = Mathf.CeilToInt(damagePerSecond * Time.deltaTime);
        character.TakeDamage(damage);
    }

    protected override void OnRemove(Character character)
    {
        Debug.Log($"{character.Name} is no longer poisoned.");
    }
}

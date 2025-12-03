using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class SkillBook : MonoBehaviour
{
    public List<Skill> skillsSet = new List<Skill>();
    public GameObject[] skillEffects;
    private List<BuffSkill> activeBuffs = new List<BuffSkill>();

    Player player;

    public void Start()
    {
        player = GetComponent<Player>();

        skillsSet.Add(new SpeedBuff(1.5f, 5f));
        skillsSet.Add(new AttackBuff(1.5f, 5f));
        skillsSet.Add(new InvincibleBuff(5f));
        skillsSet.Add(new SelfAttackDebuff(0.5f, 5f));
        skillsSet.Add(new SlowDebuff(0.5f, 5f));
        skillsSet.Add(new Poison(5f, 2));
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) UseSkill(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) UseSkill(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) UseSkill(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) UseSkill(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) UseSkill(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) UseSkill(5);
        


        // Update active buffs/debuffs
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            activeBuffs[i].UpdateSkill(player);
            if (activeBuffs[i].timer <= 0)
            {
                activeBuffs.RemoveAt(i);
            }
        }
    }

    public void UseSkill(int index)
    {
        if (index < 0 || index >= skillsSet.Count) return;

        Skill skill = skillsSet[index];
        if (!skill.IsReady(Time.time))
        {
            Debug.Log($"Skill '{skill.skillName}' is on cooldown.");
            return;
        }

        if (skill is BuffSkill buffSkill)
        {
            buffSkill.Activate(player);
            if (buffSkill.timer > 0) activeBuffs.Add(buffSkill);
        }
        else
        {
            skill.Activate(player);
        }

        skill.TimeStampSkill(Time.time);

        if (skillEffects != null && index < skillEffects.Length)
        {
            GameObject g = Instantiate(skillEffects[index], transform.position, Quaternion.identity, transform);
            Destroy(g, 1f);
        }
    }
}

using UnityEngine;

public class Potion : Item
{
    public int LevelIncrease = 1;

    public Potion(Potion potion) : base(potion)
    {
        LevelIncrease = potion.LevelIncrease;
    }

    public override void OnCollect(Player player)
    {
        // ตรวจว่าเก็บได้ไหม (ถ้ามีระบบ Requirement)
        if (unlockRequirement != null && !unlockRequirement.CanUnlock(player))
        {
            Debug.LogWarning($"{Name} ต้องการเลเวล {unlockRequirement.RequiredLevel} แต่ Player มีเลเวล {player.Level}");
            return;
        }

        Debug.Log($"Collected {Name}, +{LevelIncrease} Level");

        // เพิ่มเลเวล
        player.Level += LevelIncrease;
        UIManager.Instance.UpdateLevel(player.Level);

        // เพิ่มให้ Inventory ถ้าคุณมีระบบเก็บไอเทม
        player.AddItem(this);

        // ปิด Collider + ซ่อนจากฉาก
        itemcollider.enabled = false;
        gameObject.SetActive(false);
    }
}

using System;
using UnityEngine;

public interface Idestoryable
{
    int health { get; set; }
    int maxHealth { get; set; }

    // Method ไม่ควรมีการ implement ใน interface, แค่ประกาศ signature
    void TakeDamage(int damageAmount);

    // Event ประกาศให้ class ที่ implement รับไปใช้งาน
    event Action<Idestoryable> OnDestory;

}

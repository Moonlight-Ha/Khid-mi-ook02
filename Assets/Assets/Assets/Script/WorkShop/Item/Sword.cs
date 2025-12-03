using UnityEngine;

public class Sword : Item
{
    public int Damage = 25;

    private void Start()
    {
        pickupLevel = 2; 
        useLevel = 5;    
    }

    public override void OnCollect(Player player)
    {
        base.OnCollect(player);
    }

    public Sword(Sword sword) : base(sword)
    {
        Damage = sword.Damage;
    }

    public override void Use(Player player)
    {
        if (player.Level < useLevel)
        {
            Debug.LogWarning($"{Name} ต้องการเลเวล {useLevel} เพื่อใส่!");
            return;
        }

        // ติดตั้งที่มือขวา
        transform.SetParent(player.RightHand);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(90, 0, 0);
        gameObject.SetActive(true);

        

        if (player.inventory.Contains(this))
            player.inventory.Remove(this);

        Debug.Log($"{player.Name} ใส่ {Name}, Damage +{Damage}");
    }

    private  void _OnTriggerEnter(Collider other)
    {
        Idestoryable enemy = other.GetComponent<Idestoryable>();
        if (enemy != null)
        {
            enemy.TakeDamage(player.Damage);
            Debug.Log($"Hit {other.name} for {player.Damage} damage");
        }
    }

}

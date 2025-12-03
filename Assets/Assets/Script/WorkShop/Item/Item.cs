using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Item : Identity
{
    private Collider _collider;
    public int pickupLevel = 1;  
    public int useLevel = 1;     

    public UnlockRequirement unlockRequirement;
    protected Collider itemcollider {
        get {
            if (_collider == null) {
                _collider = GetComponent<Collider>();
                _collider.isTrigger = true;
            }
            return _collider;
        }
    }

    public override void SetUP() {
        base.SetUP();
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
    }
    public Item() { 
    }
    public Item(Item item)
    {
        this.Name = item.Name;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                OnCollect(player);
            }
        }
    }
    public override void OnCollect(Player player)
    {
        if (player.Level < pickupLevel)
        {
            Debug.Log($"{Name} ต้องการเลเวล {pickupLevel} เพื่อเก็บ!");
            return;
        }

        if (player.AddItem(this))
        {
            gameObject.SetActive(false);
            Debug.Log($"เก็บ {Name} เข้าคลัง");
        }
    }
    public virtual void Use(Player player)
    {
        Debug.Log($"Using {Name}");
    }


    public bool IsUnlocked(Player player)
    {
        if (unlockRequirement == null) return true;
        return unlockRequirement.CanUnlock(player);
    }

   
    }

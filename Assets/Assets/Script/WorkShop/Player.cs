using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    [Header("Player Stats")]
    public int Level = 1;
   
    public int MaxInventorySlots = 10;   

    [Header("Inventory & Hand")]
    public List<Item> inventory = new List<Item>();
    public Transform RightHand;
    public Transform LeftHand;

    private int selectedInventoryIndex = 0; 

    // Movement Input
    private Vector3 _inputDirection;
    private bool _isAttacking = false;
    private bool _isInteract = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        health = maxHealth;

        UIManager.Instance.UpdateHP(health, maxHealth);
        UIManager.Instance.UpdateLevel(Level);
    }

    void Update()
    {
        HandleInput();
        HandleInventoryUse();
    }

    public void FixedUpdate()
    {
        Move(_inputDirection);
        Turn(_inputDirection);
        Attack(_isAttacking);
        Interact(_isInteract);
    }

    private void HandleInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        _inputDirection = new Vector3(x, 0, y);

        if (Input.GetMouseButtonDown(0))
            _isAttacking = true;

        if (Input.GetKeyDown(KeyCode.E))
            _isInteract = true;
    }

    private void HandleInventoryUse()
    {
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (inventory.Count == 0)
            {
                Debug.Log("Inventory ว่าง!");
                return;
            }

            
            Item itemToUse = inventory[selectedInventoryIndex];
            Debug.Log($"พยายามใช้ไอเทม: {itemToUse.Name}");

            itemToUse.Use(this); 

            
            if (!inventory.Contains(itemToUse))
            {
                if (selectedInventoryIndex >= inventory.Count)
                    selectedInventoryIndex = 0;
            }
        }

        
        if (Input.GetKeyDown(KeyCode.X))
        {
            selectedInventoryIndex--;
            if (selectedInventoryIndex < 0)
                selectedInventoryIndex = inventory.Count - 1;

            Debug.Log($"เลือกไอเทมใน Inventory: {inventory[selectedInventoryIndex].Name}");
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            selectedInventoryIndex++;
            if (selectedInventoryIndex >= inventory.Count)
                selectedInventoryIndex = 0;

            Debug.Log($"เลือกไอเทมใน Inventory: {inventory[selectedInventoryIndex].Name}");
        }
    }

    
    public bool AddItem(Item item)
    {
        if (inventory.Count >= MaxInventorySlots)
        {
            Debug.LogWarning("Inventory เต็ม!");
            return false;
        }

        inventory.Add(item);
        Debug.Log($"{item.Name} ถูกเก็บใน Inventory!");
        return true;
    }

    public void Attack(bool isAttacking)
    {
        if (!isAttacking) return;

        animator.SetTrigger("Attack");

        var target = InFront as Idestoryable;
        if (target != null)
        {
            target.TakeDamage(Damage);
            Debug.Log($"{gameObject.name} โจมตี {Damage} damage!");
        }

        _isAttacking = false;
    }

    private void Interact(bool interactable)
    {
        if (!interactable) return;

        IInteractable target = InFront as IInteractable;
        if (target != null)
        {
            target.Interact(this);
        }

        _isInteract = false;
    }

   

   

}

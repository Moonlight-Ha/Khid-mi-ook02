using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Character : Identity, Idestoryable
{

    public GameObject DropItem;
    public event Action<Idestoryable> _OnDestory;
    public bool isInvincible = false;
    private int _health;
    public int health
    {
        get => _health;
        set => _health = Mathf.Clamp(value, 0, _maxHealth);
    }

    [SerializeField]
    private int _maxHealth = 200;
    public int maxHealth { get => _maxHealth; set => _maxHealth = value; }

    public int Damage = 10;
    public int Defense = 10;
    public float movementSpeed = 5f;

    protected Animator animator;
    protected Rigidbody rb;
    private Quaternion newRotation;

    // Implement event from Idestoryable interface
    public event Action<Idestoryable> OnDestory;
    
    public override void SetUP()
    {
        base.SetUP();
        health = maxHealth;
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError($"Animator not found on {gameObject.name}");
    }

    // Implement TakeDamage method as defined in Idestoryable
    public void TakeDamage(int amount)
    {
        if (isInvincible)
        {
            Debug.Log($"{Name} is invincible! No damage taken.");
            
            return;

           
        }

        amount = Mathf.Clamp(amount - Defense, 1, amount);
        health -= amount;

        if (health <= 0)
        {
            OnDestory?.Invoke(this);
            Destroy(gameObject);
        }
        
        if (health <= 0)
        {
            Debug.Log(transform.position);
            GameObject g = Instantiate(DropItem, transform.position, Quaternion.identity);
            g.transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
            _OnDestory?.Invoke(this);
            Destroy(gameObject);

            UIManager.Instance.UpdateHP(health, maxHealth);
        }
    }

    public virtual void Heal(int amount)
    {
        health += amount;
        UIManager.Instance.UpdateHP(health, maxHealth);
    }

    protected virtual void Turn(Vector3 direction)
    {
        if (direction != Vector3.zero)
            newRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, newRotation, Time.deltaTime * 15f);
    }

    protected virtual void Move(Vector3 direction)
    {
        rb.linearVelocity = new Vector3(direction.x * movementSpeed, rb.linearVelocity.y, direction.z * movementSpeed);
        animator.SetFloat("Speed", rb.linearVelocity.magnitude);
    }
}

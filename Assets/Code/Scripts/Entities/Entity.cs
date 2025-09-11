using System;
using JetBrains.Annotations;
using UnityEngine;

[RequireComponent(typeof(AttackSystem))]
public abstract class Entity : MonoBehaviour
{
    [SerializeField] protected float health = 100f;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected bool invincible = false;
    [Tooltip("Reference to the attack system component. If null, the entity will search for an AttackSystem component on itself. If none is found, attacks will be disabled.")]
    
    protected AttackSystem AttackSystem;
    
    protected virtual void Awake()
    {
        AttackSystem = GetComponent<AttackSystem>();
    }

    public float Health => health;
    public float MaxHealth => maxHealth;
    public float MoveSpeed => moveSpeed;
    public bool Invincible => invincible;
    
    public virtual bool TakeDamage(float amount, [CanBeNull] Entity attacker = null)
    {
        if (invincible || IsDead()) return false;
        
        health -= amount;
        
        if (IsDead())
            OnDie();

        return true;
    }

    public virtual bool Heal(float amount, [CanBeNull] Entity healer = null)
    {
        if (IsDead()) return false;
        
        health = Math.Min(maxHealth, health+amount);

        return true;
    }

    protected virtual void OnDie()
    {
        // Default death behavior
        Destroy(gameObject);
    }
    
    public virtual bool IsAlive()
    {
        return health > 0f;
    }
    
    public virtual bool IsDead()
    {
        return !IsAlive();
    }


    public virtual Vector3 GetAttackStartPosition()
    {
        return transform.position;
    }
    
    public virtual Vector3 GetAttackDirection()
    {
        return transform.forward;
    }
}

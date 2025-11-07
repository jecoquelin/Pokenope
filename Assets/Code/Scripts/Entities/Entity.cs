using System;
using JetBrains.Annotations;
using UnityEngine;

[RequireComponent(typeof(AttackSystem))]
public abstract class Entity : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] protected float health = 100f;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected bool invincible = false;
    
    [Header("View Settings")]
    [SerializeField] [CanBeNull] private GameObject head;
    [SerializeField, Range(0f, 180f)] private float horizontalFov = 130f;
    [SerializeField, Range(0f, 180f)] private float verticalFov = 80f;
    [SerializeField] private float viewDistance = 30f;
    
    [Header("Components")]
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

    public virtual GameObject GetHead()
    {
        return head ?? gameObject;
    }
    
    public bool CanSee(GameObject otherObject)
    {
        var other = otherObject.TryGetComponent<Entity>(out var entity)
            ? entity.GetHead()
            : otherObject;
        
        print("Checking visibility to " + other.name);
        print("Other position: " + other.transform.position);
            
        var me = GetHead();
        var posMe = me.transform.position;
        var posOther = other.transform.position;
        
        var toOther = posOther - posMe;
        var dist = toOther.sqrMagnitude;
        
        print("Distance squared: " + dist + ", View distance squared: " + viewDistance);
        
        if (dist > viewDistance) return false;
        
        print("Within view distance");
        
        toOther.Normalize();
        
        var meForward = me.transform.forward;
        var meUp = me.transform.up;
        
        var rightMe = Vector3.Cross(meForward, meUp).normalized;
        var upLocal = Vector3.Cross(rightMe, meForward).normalized;
        
        var vForward = Vector3.Dot(toOther, meForward);
        var vRight = Vector3.Dot(toOther, rightMe);
        var vUp = Vector3.Dot(toOther, upLocal);
        
        var angleH = Mathf.Atan2(vRight, vForward) * Mathf.Rad2Deg;
        var angleV = Mathf.Atan2(vUp, vForward) * Mathf.Rad2Deg;
        
        // === DEBUG VISUEL ===
        // Centre du cône
        Debug.DrawRay(posMe, meForward * viewDistance, Color.green);

        // Limites horizontales
        var rotRight = Quaternion.AngleAxis(horizontalFov * 0.5f, meUp);
        var rotLeft = Quaternion.AngleAxis(-horizontalFov * 0.5f, meUp);
        Debug.DrawRay(posMe, rotRight * meForward * viewDistance, Color.yellow);
        Debug.DrawRay(posMe, rotLeft * meForward * viewDistance, Color.yellow);

        // Limites verticales
        var rotUp = Quaternion.AngleAxis(verticalFov * 0.5f, rightMe);
        var rotDown = Quaternion.AngleAxis(-verticalFov * 0.5f, rightMe);
        Debug.DrawRay(posMe, rotUp * meForward * viewDistance, Color.cyan);
        Debug.DrawRay(posMe, rotDown * meForward * viewDistance, Color.cyan);
        
        print("Angle H: " + angleH + ", Angle V: " + angleV);
        
        if (Mathf.Abs(angleH) > horizontalFov * 0.5f || Mathf.Abs(angleV) > verticalFov * 0.5f)
            return false;
        
        print("Within FOV");

        Debug.DrawRay(posMe, toOther * viewDistance, Color.red);
        if (!Physics.Raycast(posMe, toOther, out var hit, viewDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return false;
        
        print("Raycast hit: " + hit.collider.gameObject.name);
        
        return hit.collider.gameObject == other;
    }
}

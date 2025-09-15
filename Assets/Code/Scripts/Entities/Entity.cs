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
    [SerializeField, Range(0f, 180f)] private float horizontalFov = 90f;
    [SerializeField, Range(0f, 180f)] private float verticalFov = 60f;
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

    protected virtual GameObject GetHead()
    {
        return head ?? gameObject;
    }
    
    public bool CanSee(GameObject other)
    {
        var cosH = Mathf.Cos(horizontalFov * 0.5f * Mathf.Deg2Rad);
        var cosV = Mathf.Cos(verticalFov * 0.5f * Mathf.Deg2Rad);
        var sqrViewDistance = viewDistance * viewDistance;

        head = GetHead();
        if (!head) return false;
        
        var pos = head.transform.position;

        var otherHead = other.TryGetComponent<Entity>(out var entity)
            ? entity.GetHead()
            : other;
        
        var targetPos = otherHead.transform.position;

        var toTarget = targetPos - pos;
        var sqrDistance = toTarget.sqrMagnitude;
        if (sqrDistance > sqrViewDistance) return false;

        var dir = toTarget.normalized;

        var forwardXZ = head.transform.forward;
        forwardXZ.y = 0f;
        forwardXZ.Normalize();

        var dirXZ = dir;
        dirXZ.y = 0f;
        dirXZ.Normalize();

        var dotH = Vector3.Dot(forwardXZ, dirXZ);
        if (dotH < cosH) return false;

        var dotV = Vector3.Dot(head.transform.forward, dir);
        if (dotV < cosV) return false;

        if (Physics.Raycast(pos, dir, out var hit, Mathf.Sqrt(sqrDistance)))
            return hit.collider.gameObject == other;

        return false;
    }
}

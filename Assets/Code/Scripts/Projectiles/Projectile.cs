using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float speed = 10f;
    [SerializeField] protected float lifeTime = 5f;
    
    protected Entity Owner;
    protected Vector3 Direction;
    
    protected Rigidbody Rb;
    
    protected void Awake()
    {
        Destroy(gameObject, lifeTime);
        Rb = GetComponent<Rigidbody>();
    }

    protected virtual void OnOverlap(GameObject other)
    {
        var entity = other.GetComponent<Entity>();

        if (entity != null)
        {
            if (entity == Owner) return;
            entity.TakeDamage(damage);
        }
            

        Destroy(gameObject);
    }
    
    protected virtual void OnCollisionEnter(Collision other)
    {
        OnOverlap(other.gameObject);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        OnOverlap(other.gameObject);
    }
    
    public void SetOwner(Entity owner)
    {
        Owner = owner;
    }
    
    public virtual void SetDirection(Vector3 direction)
    {
        Direction = direction.normalized;
        transform.rotation = Quaternion.LookRotation(Direction); 
        Rb.linearVelocity = Direction * speed;
    }
}
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 5f;
    
    private Entity _owner;
    private Vector3 _direction;
    
    private Rigidbody _rb;
    
    private void Start()
    {
        Destroy(gameObject, lifeTime);
        _rb = GetComponent<Rigidbody>();
        _rb.linearVelocity = transform.forward * speed;
    }

    private void OnOverlap(GameObject other)
    {
        var entity = other.GetComponent<Entity>();
        if (entity == null) return;
        if (entity == _owner) return;
        
        entity.TakeDamage(damage);

        Destroy(gameObject);
    }
    
    private void OnCollisionEnter(Collision other)
    {
        OnOverlap(other.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnOverlap(other.gameObject);
    }
    
    public void SetOwner(Entity owner)
    {
        _owner = owner;
    }
    
    public void SetDirection(Vector3 direction)
    {
        _direction = direction.normalized;
        transform.rotation = Quaternion.LookRotation(_direction); 
        _rb.linearVelocity = _direction * speed;
    }
}
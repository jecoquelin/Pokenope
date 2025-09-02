using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 5f;
    
    protected Rigidbody Rigidbody;
    
    private void Start()
    {
        Destroy(gameObject, lifeTime);
        Rigidbody = GetComponent<Rigidbody>();
        Rigidbody.linearVelocity = transform.forward * speed;
    }

    private void OnOverlap(GameObject other)
    {
        var entity = other.GetComponent<Entity>();
        if (entity == null) return;
        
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
}
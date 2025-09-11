using System;
using UnityEngine;


public class SprayAttack : MonoBehaviour
{
    [Tooltip("Damages per second")]
    [SerializeField] private float damage = 0.001f;
    [Tooltip("In seconds")]
    [SerializeField] private float duration = 5f;

    [SerializeField] private GameObject root;
    
    private Entity _owner;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(root, duration);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SetOwner(Entity owner)
    {
        _owner = owner;
    }

    private void OnParticleCollision(GameObject other)
    {
        var entity = other.GetComponent<Entity>();

        if (!entity) return;
        if (entity == _owner) return;
        entity.TakeDamage(damage);
    }
}

using UnityEngine;

public class PokeballProjectile : Projectile
{
    protected override void OnOverlap(GameObject other)
    {
        var entity = other.GetComponent<Entity>();
        if (entity == null) return;
        
        if (entity == Owner) return;
        entity.TakeDamage(damage);
        Destroy(gameObject);
    }

    protected override void OnCollisionEnter(Collision other) {}
    
    public override void SetDirection(Vector3 direction)
    {
        base.SetDirection(direction);
        
        // Add angular velocity on a random axis depending on the speed of the projectile
        // var randomAxis = Random.onUnitSphere;
        // var randomAngularVelocity = speed * 2f * Random.Range(0.75f, 1.75f);
        // Rb.angularVelocity = randomAxis * randomAngularVelocity;
    }
}

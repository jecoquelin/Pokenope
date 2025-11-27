using UnityEngine;
using UnityEngine.Serialization;

public class FlameProjectile : Projectile
{
    [SerializeField] private ParticleSystem trailParticles;
    
    protected override void Awake()
    {
        base.Awake();
        // Start flame particles
        if (trailParticles != null)
            trailParticles.Play();
    }
    
    public override void Kill(float t = 0f)
    {
        // Disable visuals and physics immediately
        GetComponent<Collider>().enabled = false;
        GetComponentInChildren<Renderer>().enabled = false;
    
        // Stop particles
        if (trailParticles != null)
        {
            trailParticles.Stop();
            
            // get the particle lifetime to know when to destroy the object
            var main = trailParticles.main;
            t = main.startLifetime.constantMax;
        }
        

        // Destroy the whole object after particles have faded
        Destroy(gameObject, t);
    }
}

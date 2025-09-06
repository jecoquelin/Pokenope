using System;
using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Entity/Attacks/Projectile Attack Base", fileName = "New Projectile Attack")]
public class ProjectileAttackBase : AttackBase
{
    [SerializeField] private GameObject projectilePrefab;
    
    public override void Execute(Entity attacker)
    {
        var startPosition = attacker.GetAttackStartPosition();
        var direction = attacker.GetAttackDirection();
        var projectile = Instantiate(projectilePrefab, startPosition, attacker.transform.rotation);
        var projectileComponent = projectile.GetComponent<Projectile>();
        projectileComponent.SetOwner(attacker);
        projectileComponent.SetDirection(direction);
        
        // Throw the projectile in the specified direction
        // var rigidbody = projectile.GetComponent<Rigidbody>();
        // rigidbody.linearVelocity = direction * 50f;
         
    }
}

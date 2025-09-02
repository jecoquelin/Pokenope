using System;
using JetBrains.Annotations;
using UnityEngine;

public abstract class ProjectileAttackBase : AttackBase
{
    [SerializeField] private GameObject projectilePrefab;
    //
    // private void OnValidate()
    // {
    //     if (projectilePrefab == null)
    //     {
    //         Debug.LogWarning($"{nameof(projectilePrefab)} est vide sur {gameObject.name}", this);
    //     }
    //     else if (projectilePrefab.GetComponent<Projectile>() == null)
    //     {
    //         Debug.LogWarning($"{nameof(projectilePrefab)} n'a pas de composant {nameof(Projectile)} sur {gameObject.name}", this);
    //     }
    // }
    
    public override void Execute(Entity attacker)
    {
        Instantiate(projectilePrefab, attacker.transform.position + attacker.transform.forward, Quaternion.identity);
    }
}

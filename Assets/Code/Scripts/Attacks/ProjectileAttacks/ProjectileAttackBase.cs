using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Entity/Attacks/Projectile Attack Base", fileName = "New Projectile Attack")]
public class ProjectileAttackBase : AttackBase
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] [CanBeNull] private AudioClip startSound;
    
    public override GameObject Execute(Entity attacker, Transform fromPoint = null)
    {
        Vector3 startPosition;
        Vector3 direction;

        if (fromPoint != null) {
            startPosition = fromPoint.position;
            direction = fromPoint.forward;
        }
        else {
            startPosition = attacker.GetAttackStartPosition();
            direction = attacker.GetAttackDirection();
        }

        var projectile = Instantiate(projectilePrefab, startPosition, attacker.transform.rotation);
        var projectileComponent = projectile.GetComponent<Projectile>();
        projectileComponent.SetOwner(attacker);
        projectileComponent.SetDirection(direction);
        
        if (startSound != null)
            AudioSource.PlayClipAtPoint(startSound, startPosition);

        return projectile;
    }
}

using UnityEngine;

[CreateAssetMenu(menuName = "Game/Entity/Attacks/Raycast Attack Base", fileName = "New Raycast Attack")]
public class SprayAttackBase : AttackBase
{
    [SerializeField] private GameObject animationPrefab;
    
    public override GameObject Execute(Entity attacker, Transform fromPoint = null)
    {
        var startPosition = fromPoint != null ? fromPoint.position : attacker.GetAttackStartPosition();
        var rotation = fromPoint != null ? fromPoint.rotation : attacker.transform.rotation;
        
        var animation = Instantiate(animationPrefab, startPosition, rotation);
        var sprayAttackComponent = animation.GetComponentsInChildren<SprayAttack>()[0];
        sprayAttackComponent.SetOwner(attacker);
        
        animation.transform.SetParent(attacker.transform);

        return animation;
    }
}

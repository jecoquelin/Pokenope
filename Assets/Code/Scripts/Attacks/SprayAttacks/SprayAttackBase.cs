using UnityEngine;

[CreateAssetMenu(menuName = "Game/Entity/Attacks/Raycast Attack Base", fileName = "New Raycast Attack")]
public class SprayAttackBase : AttackBase
{
    [SerializeField] private GameObject animationPrefab;
    
    public override void Execute(Entity attacker, Transform fromPoint = null)
    {
        var startPosition = fromPoint != null ? fromPoint.position : attacker.GetAttackStartPosition();
        var animation = Instantiate(animationPrefab, startPosition, attacker.transform.rotation);
        animation.transform.SetParent(attacker.transform);
    }
}

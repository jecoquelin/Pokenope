using UnityEngine;

public abstract class AttackBase : ScriptableObject
{
    [SerializeField] protected float damage = 1f;

    public abstract void Execute(Entity attacker, Vector3 startPosition, Vector3 direction);
}

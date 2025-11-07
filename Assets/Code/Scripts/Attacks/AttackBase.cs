using JetBrains.Annotations;
using UnityEngine;

public abstract class AttackBase : ScriptableObject
{
    [SerializeField] protected float damage = 1f;

    public abstract void Execute(Entity attacker, [CanBeNull] Transform fromPoint = null);
}

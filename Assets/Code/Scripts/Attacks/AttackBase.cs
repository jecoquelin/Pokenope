using JetBrains.Annotations;
using UnityEngine;

public abstract class AttackBase : ScriptableObject
{
    [SerializeField] protected float damage = 1f;

    public abstract GameObject Execute(Entity attacker, [CanBeNull] Transform fromPoint = null);
}

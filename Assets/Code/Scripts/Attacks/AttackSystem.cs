using JetBrains.Annotations;
using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    [SerializeField] public AttackEntry[] attackEntries;
    
    private bool IsValidIndex(int index)
    {
        return index >= 0 && index < attackEntries.Length;
    }
    
    public bool PerformAttack(int index, Entity from, [CanBeNull] Transform fromPoint = null, [CanBeNull] GameObject attachTo = null)
    {
        if (!IsValidIndex(index))
            return false;

        var attackEntry = attackEntries[index];
        var attack = attackEntry.attack;

        if (attackEntry.lastAttackTime > 0 && Time.time < attackEntry.lastAttackTime + attackEntry.cooldown)
            return false;
        
        if (fromPoint == null && attachTo != null)
        {
            fromPoint = attachTo.transform;
        }
        
        var attackObject = attack.Execute(from, fromPoint);
        
        if (attachTo != null && attackObject != null)
            attackObject.transform.SetParent(attachTo.transform);
        
        attackEntry.lastAttackTime = Time.time;
        
        return true;
    }
    
    public float GetRemainingCooldown(int index)
    {
        if (!IsValidIndex(index))
            return 0;

        var attackEntry = attackEntries[index];
        
        if (attackEntry.lastAttackTime <= 0)
            return 0;

        var remaining = (attackEntry.lastAttackTime + attackEntry.cooldown) - Time.time;
        return Mathf.Max(0, remaining);
    }
}
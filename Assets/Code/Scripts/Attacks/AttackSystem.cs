using System.Collections.Generic;
using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    public AttackBase[] attacks;
    
    public bool PerformAttack(int index, Entity from)
    {
        if (index < 0 || index >= attacks.Length)
            return false;

        var attack = attacks[index];
        
        attack.Execute(from, from.GetAttackStartPosition(), from.GetAttackDirection());
        
        return true;
    }
}
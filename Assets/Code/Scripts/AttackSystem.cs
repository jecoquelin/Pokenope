using System.Collections.Generic;
using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    [SerializeField] private AttackBase[] attacks;
    
    public bool PerformAttack(int index)
    {
        if (index < 0 || index >= attacks.Length)
            return false;

        var attack = attacks[index];
        Instantiate(attack, transform.position, transform.rotation);
        
        return true;
    }
}
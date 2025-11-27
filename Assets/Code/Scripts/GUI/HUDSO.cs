using JetBrains.Annotations;
using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.Serialization;
using Math = System.Math;

[CreateAssetMenu(fileName = "HUDBinds", menuName = "Game/HUD/Binds")]
public class HUDBinds : ScriptableObject
{
    public decimal attackEmberRemainingCooldown;
    
    public void SetAttackEmberCooldown(float cooldown)
    {
        attackEmberRemainingCooldown = Math.Round((decimal)cooldown, 1);
        
    }
}

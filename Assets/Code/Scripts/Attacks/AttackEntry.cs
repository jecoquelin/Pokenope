using JetBrains.Annotations;
using UnityEngine;

[System.Serializable]
public class AttackEntry
{
    public AttackBase attack;
    public float cooldown = 1f;

    [HideInInspector] public float lastAttackTime = -1f;
}

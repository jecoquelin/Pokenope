using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class HUDController : MonoBehaviour
{
    [SerializeField] private UIDocument hudDocument;
    
    private VisualElement _root;
    private VisualElement[] _attacks;
    private int _attackCount;
    
    private ProgressBar _healthBar;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _root = hudDocument.rootVisualElement;
        _attacks = _root.Q<VisualElement>("Attacks").Children().ToArray();
        _attackCount = _attacks.Length;
        
        _healthBar = _root.Q<ProgressBar>("HealthBar");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SetAttackCooldown(int attackIndex, float cooldown)
    {
        if (attackIndex < 0 || attackIndex >= _attackCount)
            return;
        
        var attackElement = _attacks[attackIndex];
        
        attackElement.EnableInClassList("hud-attack-cooldown", cooldown > 0);
        attackElement.Q<Label>().text = cooldown > 0 ? cooldown.ToString("F1") : "";
    }
    
    public void UpdateAttacks(AttackSystem attackSystem)
    {
        for (var i = 0; i < _attackCount; i++)
            SetAttackCooldown(i, attackSystem.GetRemainingCooldown(i));
    }
    
    public void UpdateHealth(float health)
    {
        _healthBar.value = health;
    }
}

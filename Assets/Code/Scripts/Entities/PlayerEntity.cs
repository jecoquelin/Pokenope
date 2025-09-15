using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerEntity : Entity
{
    protected Camera _camera; 
        
    [SerializeField] private HUDController hud;
    
    [CanBeNull] private Interactable _currentInteractable;

    private GameObject _attackPoint;
    
    public static Camera GetCamera()
    {
        return Camera.main;
    }
    
    public Camera Camera => _camera;
    
    void Start()
    {
        _attackPoint = gameObject.transform.Find("AttackPoint").gameObject;
        _camera = GetCamera();
    }

    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        hud.UpdateAttacks(AttackSystem);
    }

    /// <summary>
    /// Only for debugging purposes
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="attacker"></param>
    /// <returns></returns>
    public override bool TakeDamage(float amount, Entity attacker = null)
    {
        var taken = base.TakeDamage(amount, attacker);
        Debug.Log($"Player took {amount} damage, current health: {health}");
        return taken;
    }
    
    protected override void OnDie()
    {
        // Custom death behavior for player
        Debug.Log("Player has died!");
    }

    
    
    public void SetCurrentInteractable([CanBeNull] Interactable interactable = null)
    {
        Debug.Log("Setting current interactable to: " + (interactable != null ? interactable.name : "null"));
        _currentInteractable = interactable;
    }

    private void OnTriggerEnter(Collider other)
    {
        var interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;
        
        SetCurrentInteractable(interactable);
    }
    
    private void OnTriggerExit(Collider other)
    {
        var interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;
        
        if (_currentInteractable == interactable)
            SetCurrentInteractable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.canceled) return;
        if (_currentInteractable == null) return;
        _currentInteractable.Interact(this);
    }

    public override Vector3 GetAttackStartPosition()
    {
        return _attackPoint.transform.position;
    }

    public override Vector3 GetAttackDirection()
    {
        return Camera.transform.forward;
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.canceled) return;
        AttackSystem.PerformAttack(0, this);
    }
    
    public void OnSecondaryAttack(InputAction.CallbackContext context)
    {
        if (!context.canceled) return;
        AttackSystem.PerformAttack(1, this);
    }
    
    public void OnSpecialAttack(InputAction.CallbackContext context)
    {
        if (!context.canceled) return;
        AttackSystem.PerformAttack(2, this);
    }
}
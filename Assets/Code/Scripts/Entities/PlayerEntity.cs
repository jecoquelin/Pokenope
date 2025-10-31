using System;
using JetBrains.Annotations;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerEntity : Entity
{
    [SerializeField] private HUDController hud;

    [CanBeNull] private Interactable _currentInteractable;

    // [SerializeField] private float speed = 5f;

    // private CharacterController controller;
    private GameObject _attackPoint;

    private bool hidden;
    public bool Hidden
    {
        get => hidden;
        set => hidden = value;
    }

    public XROrigin xrOrigin;
    
    public static Camera GetCamera()
    {
        return Camera.main;
    }
    
    void Start()
    {
        _attackPoint = gameObject.transform.Find("AttackPoint").gameObject;
        // controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // float x = Input.GetAxis("Horizontal"); // Q/D
        // float z = Input.GetAxis("Vertical");   // Z/S

        // Vector3 move = transform.right * x + transform.forward * z;
        // controller.Move(move * speed * Time.deltaTime);
        
    }

    public void SetPosition(Vector3 newPos)
    {
        xrOrigin.transform.position = newPos;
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
        interactable.OnEnterArea(this);
    }

    private void OnTriggerExit(Collider other)
    {
        var interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;

        if (_currentInteractable == interactable)
            SetCurrentInteractable();
            interactable.OnExitArea(this);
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
        return GetCamera().transform.forward;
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
using System;
using JetBrains.Annotations;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using System.Collections.Generic;

public class PlayerEntity : Entity
{
    private List<ITutorialObserver> tutorialObservers = new List<ITutorialObserver>();
    
    public void RegisterTutorialObserver(ITutorialObserver observer)
    {
        if (!tutorialObservers.Contains(observer))
        {
            tutorialObservers.Add(observer);
        }
    }

    public void UnregisterTutorialObserver(ITutorialObserver observer)
    {
        tutorialObservers.Remove(observer);
    }

    private void NotifyAttackExecuted(int attackIndex)
    {
        foreach (var observer in tutorialObservers)
        {
            observer.OnAttackExecuted(attackIndex);
        }
    }

    protected Camera _camera;

    [SerializeField] private GameObject mouth;
    [SerializeField] private HUDController hud;
    [SerializeField] private GameObject hudGameObject;
    [SerializeField] private AttackSystem attackSystem;

    [CanBeNull] private Interactable _currentInteractable;

    private GameObject _attackPoint;

    private bool hidden;
    public bool Hidden
    {
        get => hidden;
        set => hidden = value;
    }

    public XROrigin xrOrigin;
    private PlayerInput _inputs;
    
    [SerializeField] private Transform leftHandTransform; 
    [SerializeField] private Transform rightHandTransform;
    public GameOver gameOverManager;
    protected AudioController AudioController;
    
    public static Camera GetCamera()
    {
        return Camera.main;
    }
    
    public Camera Camera => _camera;

    protected override void Awake()
    {
        base.Awake();
        
        AudioController = GetComponent<AudioController>();
    }
    
    void OnEnable()
    {
        _inputs = new PlayerInput();
        
        _inputs.Attack.Primary.performed += OnAttackPrimary;
        _inputs.Attack.Secondary.performed += OnAttackSecondary;
        _inputs.Attack.Special.performed += OnAttackSpecial;
        _inputs.Attack.Interact.performed += OnInteract;
        
        _inputs.Attack.Enable();
    }
    
    void OnDisable()
    {
        _inputs.Attack.Primary.performed -= OnAttackPrimary;
        _inputs.Attack.Secondary.performed -= OnAttackSecondary;
        _inputs.Attack.Special.performed -= OnAttackSpecial;
        _inputs.Attack.Interact.performed -= OnInteract;
        
        _inputs.Attack.Disable();
    }
    
    void Start()
    {
        _camera = GetCamera();
    }

    void Update()
    {
        
    }

    public void SetPosition(Vector3 newPos)
    {
        transform.position = newPos;
    }


    private void FixedUpdate()
    {
        hud.UpdateAttacks(attackSystem);
        hud.UpdateHealth(health);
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

        AudioController.PlaySound("pain");
        
        return taken;
    }
    
    protected override void OnDie()
    {
        // Custom death behavior for player
        hudGameObject.SetActive(false);
        gameOverManager.ShowGameOver("Vous êtes mort !");
        AudioController.PlaySound("gameover");
    }

    public void OnPreCapture()
    {
        SetHealth(0);
        hudGameObject.SetActive(false);
    }

    public void OnCapturedByPokeball()
    {
        gameOverManager.ShowGameOver("Vous avez été capturé :C\nMerci d'avoir essayé !");
        AudioController.PlaySound("gameover");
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
        if (_currentInteractable == null) return;
        _currentInteractable.Interact(this);
    }

    public override Vector3 GetAttackStartPosition()
    {
        return Camera.transform.position;
        // return _attackPoint.transform.position;
    }

    public override Vector3 GetAttackDirection()
    {
        return Camera.transform.forward;
    }

    // Modifier vos méthodes d'attaque existantes :
    public void OnAttackPrimary(InputAction.CallbackContext context)
    {
        attackSystem.PerformAttack(0, this, rightHandTransform);
        NotifyAttackExecuted(0);
    }
    
    public void OnAttackSecondary(InputAction.CallbackContext context)
    {
        attackSystem.PerformAttack(1, this, leftHandTransform);
        NotifyAttackExecuted(1);
    }
    
    public void OnAttackSpecial(InputAction.CallbackContext context)
    {
        attackSystem.PerformAttack(2, this, attachTo: mouth);
        NotifyAttackExecuted(2);
    }
}
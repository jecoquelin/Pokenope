using System;
using Code.Scripts.Entities.Enemies.Trainers;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

[Flags]
internal enum TrainerPatrolModes
{
    Around,
    Points,
}

[RequireComponent(typeof(NavMeshAgent), typeof(AudioController))]
public class TrainerEntity : AI<TrainerStates>
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Search = Animator.StringToHash("Search");

    [SerializeField] private GameObject hand;
    
    [Header("Path Finding [IDLE]")]
    [Min(0f)] [Tooltip("In seconds")]
    [SerializeField] private float idleMinTime = 0f;
    [Min(0f)] [Tooltip("In seconds")]
    [SerializeField] private float idleMaxTime = 5f;
    
    [Header("Path Finding [PATROL]")]
    [Tooltip("Patrol mode to use.")] [EnumButtons]
    [SerializeField] private TrainerPatrolModes patrolMode = TrainerPatrolModes.Around;
    [Tooltip("The points to patrol between if using Points mode")]
    [SerializeField] private GameObject[] patrolPoints;
    [Tooltip("Choose random point if checked. If unchecked, will follow the order of the points in loop.")]
    [SerializeField] private bool chooseRandomPoint = true;
    [Tooltip("The radius to patrol around if using Around mode")]
    [SerializeField] private float patrolRadius = 10f;
    [Tooltip("The speed when patrolling")]
    [SerializeField] private float patrolMaxSpeed = 1f;
    
    [Header("Path Finding [ATTACK]")]
    [Tooltip("The distance at which the trainer will start attacking the target")]
    [Min(0f)] [SerializeField] private float attackDistance = 10f;
    [Tooltip("The distance at which the trainer will stop walking to the target")]
    [Min(0f)] [SerializeField] private float attackStopDistance = 10f;
    [Tooltip("Attack cooldown in seconds")]
    [Min(0f)] [SerializeField] private float attackCooldown = 3f;
    [Tooltip("Attack pattern to use. 0 means the first attack, 1 the second, etc.")]
    [SerializeField] private int[] attackPattern = {0};
    
    [Header("Path Finding [SEARCH]")]
    [Min(1f)] [Tooltip("In seconds")]
    [SerializeField] private float searchMinTime = 3f;
    [Min(1f)] [Tooltip("In seconds")]
    [SerializeField] private float searchMaxTime = 7f;
    
    [SerializeField] private GameObject lifeText;
    private TextMeshProUGUI _lifeTextMesh;
    private int _currentPatrolPointIndex = 0;
    private bool _hasIdleState;
    private float _currentIdleWaitTime = 0f;
    private float _currentSearchWaitTime = 0f;
    private int _currentAttackIndex = 0;
    private float _defaultStoppingDistance;
    private Vector3 _lastSeenPoint;
    
    protected NavMeshAgent Agent;
    protected Animator Animator;
    protected GameObject Body;
    protected GameObject Player;
    protected PlayerEntity PlayerEntity;
    protected GameObject Target;
    protected Entity TargetEntity;
    protected CapsuleCollider Collider;
    protected AudioController AudioController;
    
    private void Start()
    {
        Agent = GetComponent<NavMeshAgent>();
        AudioController = GetComponent<AudioController>();
        
        _lifeTextMesh = lifeText.GetComponent<TextMeshProUGUI>();
        _hasIdleState = idleMaxTime > 0f && idleMaxTime >= idleMinTime;
        _defaultStoppingDistance = Agent.stoppingDistance;
        
        Body = transform.Find("Body").gameObject;
        Animator = Body.GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        PlayerEntity = Player.GetComponent<PlayerEntity>();
        Collider = GetComponent<CapsuleCollider>();
        
        SetState(TrainerStates.Idle);
    }
    
    protected override void FixedUpdate()
    {
        if (PlayerEntity.IsDead())
        {
            Destroy(this);
            return;
        }
        
        if (IsDead()) return;
    
        var isAttacking = IsState(TrainerStates.Attack);
    
        if (CanSee(Player)) 
        {
            if (!isAttacking)
                GoAttack(Player);
        }
        else if (isAttacking) 
        {
            GoSearch();
        }
    
        base.FixedUpdate();
    
        _lifeTextMesh.text = health.ToString("F1");
    
        bool isAttackAnim = Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Animator.StringToHash("Attack");
        Agent.isStopped = isAttackAnim; 
    
        Animator.SetFloat(Speed, Agent.velocity.magnitude);
    }

    public override Vector3 GetAttackStartPosition()
    {
        return hand.transform.position;
    }

    public override Vector3 GetAttackDirection()
    {
        var direction = (TargetEntity.GetHead().transform.position - hand.transform.position).normalized;
        direction.y *= Random.Range(0.75f, 1.75f);
        return direction.normalized;
    }

    protected override void OnDie()
    {
        AudioController.PlaySound("death");
        
        Collider.enabled = false;
        Agent.enabled = false;
        Animator.enabled = false;
        lifeText.SetActive(false);
        
        Destroy(gameObject, 5f);
    }

    public override bool TakeDamage(float amount, [CanBeNull] Entity attacker = null)
    {
        if (IsDead()) return false;
        
        if (WillKillMe(amount)) 
            return base.TakeDamage(amount, attacker);
        
        AudioController.PlaySound("pain", true);
            
        // If not already attacking, attack the attacker
        if (!IsState(TrainerStates.Attack) && attacker != null)
        {
            GoAttack(attacker.gameObject);
        }

        return base.TakeDamage(amount, attacker);
    }


    /*************/
    /*** Utils ***/
    /*************/
    
    private Vector3 GetRandomAroundPoint()
    {
        var rp = Random.insideUnitCircle * 10f;

        var p = transform.position;
        p.x += rp.x;
        p.z += rp.y;

        return p;
    }

    private Vector3 GetRandomPoint()
    {
        var point = patrolPoints[Random.Range(0, patrolPoints.Length)];
        return point.transform.position;
    }

    private Vector3 GetNextPoint()
    {
        switch (patrolMode)
        {
            default:
            case TrainerPatrolModes.Around:
                return GetRandomAroundPoint();
            case TrainerPatrolModes.Points:
            {
                if (patrolPoints.Length == 0) return transform.position;
                if (chooseRandomPoint) return GetRandomPoint();

                var point = patrolPoints[_currentPatrolPointIndex];
                _currentPatrolPointIndex = (_currentPatrolPointIndex + 1) % patrolPoints.Length;

                return point.transform.position;
            }
        }
    }
    
    protected void ChangeIdleWaitingTime()
    {
        _currentIdleWaitTime = Random.Range(idleMinTime, idleMaxTime);
    }
    
    protected void ChangeSearchWaitingTime()
    {
        _currentSearchWaitTime = Random.Range(searchMinTime, searchMaxTime);
    }

    protected virtual void GoIdle()
    {
        SetState(TrainerStates.Idle);
        ChangeIdleWaitingTime();
        Agent.stoppingDistance = _defaultStoppingDistance;
        Animator.SetBool(Search, false);
    }

    protected virtual void GoPatrol()
    {
        SetState(TrainerStates.Patrol);
        Agent.SetDestination(GetNextPoint());
        Agent.stoppingDistance = _defaultStoppingDistance;
        Agent.speed = Mathf.Min(patrolMaxSpeed, MoveSpeed);
        Animator.SetBool(Search, false);
    }

    protected virtual void GoAttack(GameObject target)
    {
        Target = target;
        if (!Target) return;
        
        AudioController.PlaySound("alert");
        
        TargetEntity = Target.GetComponent<Entity>();
        SetState(TrainerStates.Attack);
        Agent.stoppingDistance = attackStopDistance;
        Agent.speed = MoveSpeed;
        Animator.SetBool(Search, false);
    }
    
    protected virtual void GoSearch()
    {
        // AudioController.PlaySound("lost_target");
        
        SetState(TrainerStates.Search);
        ChangeSearchWaitingTime();
        Agent.stoppingDistance = 0f;
        Agent.speed = MoveSpeed;
        Agent.SetDestination(Target.transform.position);
    }


    


    /**************/
    /*** States ***/
    /**************/
    
    [StateHandler((int)TrainerStates.Idle)]
    protected virtual void OnIdle()
    {
        var t = GetStateTime(); 
        
        if (!(t > _currentIdleWaitTime)) return;
        
        GoPatrol();
    }
    
    [StateHandler((int)TrainerStates.Patrol)]
    protected virtual void OnPatrol()
    {
        if (!(Agent.remainingDistance <= Agent.stoppingDistance)) return;
        
        if (_hasIdleState) {
            GoIdle();
        }
        else {
            Agent.SetDestination(GetNextPoint());
        }
    }

    protected bool AttackedAlready = false;

    [StateHandler((int)TrainerStates.Attack)]
    protected virtual void OnAttack()
    {
        var direction = Target.transform.position - transform.position;
        direction.y = 0;
    
        if (direction != Vector3.zero)
        {
            var rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10f);
        }
    
        var dist = Vector3.Distance(transform.position, Target.transform.position);
        if (dist > attackStopDistance)
        {
            Agent.SetDestination(Target.transform.position);
        }
        else
        {
            Agent.ResetPath(); // Stop moving to rotate cleanly
        }

        // 3. Attack Trigger Logic
        // Wait for cooldown AND ensure we are not currently moving fast
        if (Agent.velocity.magnitude > 0.1f && dist > attackStopDistance) return;

        var remainingAttackTime = AttackSystem.GetRemainingCooldown(attackPattern[_currentAttackIndex]);
        
        if (remainingAttackTime <= 0f)
        { 
            Animator.SetTrigger(Attack);
        }

        // switch (remainingAttackTime)
        // {
        //     case <= 0f when !AttackedAlready:
        //         Animator.SetTrigger(Attack);
        //         AudioController.PlaySound("attack");
        //         AttackedAlready = true;
        //         break;
        //     case > 0f:
        //         AttackedAlready = false;
        //         break;
        // }
    }
    
    public void OnAnimationThrowEnd()
    {
        AttackSystem.PerformAttack(attackPattern[_currentAttackIndex], this);
        _currentAttackIndex = (_currentAttackIndex + 1) % attackPattern.Length;
    }
    
    public void OnAnimationThrowStart()
    {
        AudioController.PlaySound("attack");
    }
    
    [StateHandler((int)TrainerStates.Search)]
    protected virtual void OnSearch()
    {
        var t = GetStateTime();
        
        if (Agent.remainingDistance <= 0.1f)
            Animator.SetBool(Search, true);
        
        if (t < _currentSearchWaitTime) return;
        GoIdle();
    }
}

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

[RequireComponent(typeof(NavMeshAgent))]
public class TrainerEntity : AI<TrainerStates>
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Search = Animator.StringToHash("Search");

    [SerializeField] private GameObject head;
    [SerializeField] private float viewDistance = 10f;
    [SerializeField] private float viewAngle = 45f;
    [SerializeField] private float viewHeight = 2f;
    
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
    
    [Header("Path Finding [ATTACK")]
    [Tooltip("The distance at which the trainer will start attacking the target")]
    [Min(0f)] [SerializeField] private float attackDistance = 10f;
    [Tooltip("The distance at which the trainer will stop walking to the target")]
    [Min(0f)] [SerializeField] private float attackStopDistance = 1f;
    [Tooltip("Attack cooldown in seconds")]
    [Min(0f)] [SerializeField] private float attackCooldown = 1f;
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
    private float _defaultStoppingDistance;
    private Vector3 _lastSeenPoint;
    protected NavMeshAgent Agent;
    protected Animator Animator;
    protected GameObject Body;
    protected GameObject Player;
    protected GameObject Target;
    
    private void Start()
    {
        _lifeTextMesh = lifeText.GetComponent<TextMeshProUGUI>();
        _hasIdleState = idleMaxTime > 0f && idleMaxTime >= idleMinTime;
        _defaultStoppingDistance = Agent.stoppingDistance;
        
        Agent = GetComponent<NavMeshAgent>();
        Body = transform.Find("Body").gameObject;
        Animator = Body.GetComponent<Animator>();
        Player = GameObject.Find("Player");
        
        SetState(TrainerStates.Idle);
    }
    
    protected override void FixedUpdate()
    {
        Animator.ResetTrigger(Attack);

        if (CanSee(Player)) GoAttack(Player);
        else if (IsState(TrainerStates.Attack)) GoSearch();
        
        base.FixedUpdate();
        
        _lifeTextMesh.text = health.ToString("F1");
        
        Agent.isStopped = Animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");
        Animator.SetFloat(Speed, Agent.velocity.magnitude);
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
                ;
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
        Animator.SetBool(Search, false);
    }

    protected virtual void GoAttack(GameObject target)
    {
        Target = target;
        if (!Target) return;
        SetState(TrainerStates.Attack);
        Agent.stoppingDistance = attackStopDistance;
        Animator.SetBool(Search, false);
    }
    
    protected virtual void GoSearch()
    {
        SetState(TrainerStates.Search);
        ChangeSearchWaitingTime();
        Agent.stoppingDistance = _defaultStoppingDistance;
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

    [StateHandler((int)TrainerStates.Attack)]
    protected virtual void OnAttack()
    {
        Agent.SetDestination(Target.transform.position);
        
        if (Agent.velocity.magnitude >= 0.1) return;
        
        var t = GetStateTime();
        var attackIndex = (int)(t / attackCooldown) % attackPattern.Length;
        Animator.SetTrigger(Attack);
        AttackSystem.PerformAttack(attackPattern[attackIndex], this);
    }
    
    [StateHandler((int)TrainerStates.Search)]
    protected virtual void OnSearch()
    {
        if (Agent.velocity.magnitude == 0f)
            Animator.SetBool(Search, true);
        
        var t = GetStateTime();
        
        if (t < _currentSearchWaitTime) return;
        GoIdle();
    }
}

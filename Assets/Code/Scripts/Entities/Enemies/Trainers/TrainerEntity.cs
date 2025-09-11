using System;
using Code.Scripts.Entities.Enemies.Trainers;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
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
    [Header("Path Finding [IDLE]")]
    [Min(0f)] [Tooltip("In seconds")]
    [SerializeField] private float idleMinTime = 0f;
    [Min(0f)] [Tooltip("In seconds")]
    [SerializeField] private float idleMaxTime = 10f;
    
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
    [Tooltip("The distance at which the trainer will start attacking the player")]
    [SerializeField] private float attackDistance = 10f;
    [Tooltip("The distance at which the trainer will stop attacking the player")]
    [SerializeField] private float stopDistance = 5f;
    
    
    [SerializeField] private GameObject lifeText;
    private TextMeshProUGUI _lifeTextMesh;
    private int _currentPatrolPointIndex = 0;
    private bool _hasIdleState;
    private float _currentIdleWaitTime = 0f;
    protected NavMeshAgent Agent;
    
    private void Start()
    {
        _lifeTextMesh = lifeText.GetComponent<TextMeshProUGUI>();
        _hasIdleState = idleMaxTime > 0f && idleMaxTime >= idleMinTime;
        Agent = GetComponent<NavMeshAgent>();
        SetState(TrainerStates.Idle);
    }
    
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        
        _lifeTextMesh.text = health.ToString("F1");
    }
    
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
    
    [StateHandler((int)TrainerStates.Idle)]
    protected virtual void OnIdle()
    {
        var t = GetStateTime();
        print("t: " + t + " / _currentIdleWaitTime: " + _currentIdleWaitTime);

        if (!(t > _currentIdleWaitTime)) return;
        
        Agent.SetDestination(GetNextPoint());
        SetState(TrainerStates.Patrol);
    }
    
    [StateHandler((int)TrainerStates.Patrol)]
    protected virtual void OnPatrol()
    {
        if (!(Agent.remainingDistance <= Agent.stoppingDistance)) return;
        
        if (_hasIdleState)
        {
            ChangeIdleWaitingTime();
            SetState(TrainerStates.Idle);
        }
        else
        {
            Agent.SetDestination(GetNextPoint());
        }
    }
}

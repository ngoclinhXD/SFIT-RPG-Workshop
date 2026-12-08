using System;
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public enum State { Patrol, Chase }
    
    [Header("Patrol Waypoints")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointReachDistance = 0.15f;
    
    [Header("Detection & Movement")]
    [SerializeField] private Transform target;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float loseRadius = 5f;
    [SerializeField] private float stopDistance = 1.1f;
    
    [Header("Combat Flags")]
    public bool canMove = true;
    public bool canAttack = true;

    private Rigidbody2D rb;
    private State state = State.Patrol;
    private int currentWaypointIndex = 0;

    private Vector2 moveDirection;
    private Vector2 lastMoveDirection;

    public Vector2 LastMoveDirection => lastMoveDirection;
    public bool IsMoving => moveDirection.sqrMagnitude > 0.01f;
    public bool IsInAttackRange { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if  (player != null) target = player.transform;
        }
    }

    private void Update()
    {
        if (target == null || !canMove)
        {
            moveDirection = Vector2.zero;
            IsInAttackRange = false;
            return;
        }
        
        float distance = Vector2.Distance(transform.position, target.position);

        switch (state)
        {
            case State.Patrol:
                DoPatrol();
                if (distance < detectionRadius) state = State.Chase;
                break;
            case State.Chase:
                DoChase(distance);
                if (distance > loseRadius)
                {
                    state = State.Patrol;
                    IsInAttackRange = false;
                }
                break;
        }
        
        if (IsMoving) lastMoveDirection = moveDirection;
    }

    private void DoPatrol()
    {
        IsInAttackRange = false;
        if (waypoints == null || waypoints.Length == 0)
        {
            moveDirection = Vector2.zero;
            return;
        }
        
        Transform waypoint = waypoints[currentWaypointIndex];
        Vector2 toWaypoint = waypoint.position - transform.position;

        if (toWaypoint.magnitude <= waypointReachDistance)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            moveDirection = Vector2.zero;
        }
        else
        {
            moveDirection = toWaypoint.normalized;
        }
    }

    private void DoChase(float distance)
    {
        if (distance > stopDistance)
        {
            moveDirection = (target.position - transform.position).normalized;
            IsInAttackRange = false;
        }
        else
        {
            moveDirection = Vector2.zero;
            IsInAttackRange = canAttack;
        }
    }

    private void FixedUpdate()
    {
        float speed = (state == State.Chase) ? chaseSpeed : patrolSpeed;
        rb.linearVelocity = moveDirection * speed;
    }

    public void Die()
    {
        canMove = false;
        canAttack = false;
        moveDirection = Vector2.zero;
        IsInAttackRange = false;
    }
}
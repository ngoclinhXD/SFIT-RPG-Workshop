using System;
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    enum State { Patrol, Chase }
    State state = State.Patrol;
    
    [Header("Target")]
    public Transform player;
    
    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 1f;
    public float waypointReach = 0.1f;
    
    [Header("Chase")]
    public float chaseSpeed = 2.5f;
    public float detectionRadius = 2f;
    public float loseRadius = 3f;

    int index;
    Rigidbody2D rb;
    
    void Awake() => rb = GetComponent<Rigidbody2D>();

    void FixedUpdate()
    {
        float distance = Vector2.Distance(player.position, transform.position);

        switch (state)
        {
            case State.Patrol:
                DoPatrol();
                if (distance < detectionRadius) state = State.Chase;
                break;
            case State.Chase:
                DoChase();
                if (distance < loseRadius) state = State.Patrol;
                break;
        }
    }

    void DoPatrol()
    {
        if (waypoints.Length == 0) {rb.linearVelocity = Vector2.zero; return;}

        Vector2 target = waypoints[index].position;
        Vector2 direction = (target - (Vector2)transform.position);
        
        if (direction.magnitude < waypointReach) 
            index = (index + 1) % waypoints.Length;
        
        rb.linearVelocity = direction.normalized * patrolSpeed;
    }

    void DoChase()
    {
        Vector2 distance = (player.position - transform.position).normalized;
        rb.linearVelocity = distance * chaseSpeed;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, loseRadius);
    }
}

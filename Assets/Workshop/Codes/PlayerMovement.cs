using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    public bool canMove = true;
    public bool canAttack = true;

    private Rigidbody2D rb;
    private Vector2 input;
    private Vector2 lastMoveDirection = Vector2.down;

    // Animation
    public Vector2 InputDirection => input;
    public Vector2 LastMoveDirection => lastMoveDirection;
    public bool IsMoving => input.sqrMagnitude > 0.01f;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (canMove)
        {
            input = new Vector2(
                Input.GetAxisRaw("Horizontal"), 
                Input.GetAxisRaw("Vertical")
                ).normalized;
        }
        else
        {
            input = Vector2.zero;
        }

        if (IsMoving)
        {
            lastMoveDirection = input;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * moveSpeed;
    }
    
    public void AttackStart() => canMove = false;
    public void AttackEnd() => canMove = true;

    public void Die()
    {
        canMove = false;
        canAttack = false;
        input = Vector2.zero;
    }
}
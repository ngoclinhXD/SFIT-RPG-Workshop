using System;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public enum PlayerState { Idle, Run, SpearATK, Death }
    public enum FacingDirection { Left, Right, Up, Down }
    
    private Animator animator;
    private PlayerMovement movement;
    
    private PlayerState currentState;
    private FacingDirection currentDirection = FacingDirection.Down;
    private string currentAnimation;

    private bool isAttacking;
    private bool isDead;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
    }

    private void UpdateDirection()
    {
        if (isAttacking || isDead) return;

        Vector2 direction = movement.LastMoveDirection;
        
        if (Mathf.Abs(direction.x) > 0.1f)
            currentDirection = direction.x > 0 ? FacingDirection.Right : FacingDirection.Left;
        else if (Mathf.Abs(direction.y) > 0.1f)
            currentDirection = direction.y > 0 ? FacingDirection.Up : FacingDirection.Down;
    }

    private void UpdateState()
    {
        if (isDead)
        {
            currentState = PlayerState.Death;
            return;
        }

        if (isAttacking)
        {
            currentState = PlayerState.SpearATK;
            return;
        }
        
        currentState = movement.IsMoving ? PlayerState.Run : PlayerState.Idle;
    }

    private void PlayAnimation()
    {
        string targetAnimation = $"Player{currentState}_{currentDirection}";
        
        animator.Play(targetAnimation);
        currentAnimation = targetAnimation;
        Debug.Log(targetAnimation);
    }

    private void EndAttack()
    {
        isAttacking = false;
        if (!isDead) movement.AttackEnd();
    }

    public void TriggerDeath()
    {
        isDead = true;
        isAttacking = false;
        movement.Die();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J) && movement.canAttack && !isAttacking && !isDead)
        {
            isAttacking = true;
            movement.AttackStart();
            Invoke(nameof(EndAttack), 0.4f);
        }
        
        UpdateDirection();
        UpdateState();
        PlayAnimation();
    }
}

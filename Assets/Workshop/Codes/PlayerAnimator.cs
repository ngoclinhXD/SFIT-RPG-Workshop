using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement movement;
    
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        Vector2 animDirection = GetDominantDirection(movement.LastMoveDirection);
        
        animator.SetBool(IsMovingHash, movement.IsMoving);
        animator.SetFloat(MoveXHash, movement.LastMoveDirection.x);
        animator.SetFloat(MoveYHash, movement.LastMoveDirection.y);
    }

    private Vector2 GetDominantDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > 0.1f)
            return new Vector2(Mathf.Sign(direction.x), 0f);
        else
            return new Vector2(0f, Mathf.Sign(direction.y));
    }
}

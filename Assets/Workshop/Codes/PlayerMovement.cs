using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    
    Rigidbody2D rb;
    Animator animator;
    Vector2 input;
    bool canMove = true;
    bool canATK = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float x = 0f;
        float y = 0f;

        if (canMove){
            if (Input.GetKey(KeyCode.A)) x -= 1f;
            if (Input.GetKey(KeyCode.D)) x += 1f;
            if (Input.GetKey(KeyCode.W)) y += 1f;
            if (Input.GetKey(KeyCode.S)) y -= 1f;
        }
        
        input = new Vector2(x, y).normalized;
        
        animator.SetFloat("Speed", input.sqrMagnitude);
        
        if (Input.GetKey(KeyCode.J) && canATK) animator.SetTrigger("Attack");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }
    
    public void AttackStart() => canMove = false;
    public void AttackEnd() => canMove = true;

    public void Die()
    {
        canMove = false;
        canATK = false;
        animator.SetTrigger("Dead");
    }
}
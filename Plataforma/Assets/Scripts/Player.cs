using UnityEditor;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] float speed;
    [SerializeField] GameObject playerSprite;

    [Header("Player Jump Settings")]
    [SerializeField] float jumpForce;
    [SerializeField] Transform sensorGround;
    [SerializeField] float radius;
    
    float move;
    bool jumping;
    bool onGround;

    Rigidbody2D rigidBody2D;
    SpriteRenderer spriteRender;
    Animator _animator;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();  
        spriteRender = playerSprite.GetComponent<SpriteRenderer>();
        _animator = playerSprite.GetComponent<Animator>();
    }

    private void Update()
    {
        move = Input.GetAxis("Horizontal") * speed;

        onGround = Physics2D.OverlapCircle(sensorGround.position, radius, 1 << LayerMask.NameToLayer("Ground"));

        if (Input.GetButtonDown("Jump") && onGround)
        {
            _animator.SetTrigger("pJump");
            jumping = true;
        }


        if(move > 0.0f)
        {
            spriteRender.flipX = false;
        }
        else if(move < 0.0f)
        {
            spriteRender.flipX = true;
        }

            _animator.SetFloat("pMover", Mathf.Abs(move));
            _animator.SetBool("pGround", onGround);
    }

    private void FixedUpdate()
    {
        rigidBody2D.linearVelocity = new Vector2(move, rigidBody2D.linearVelocityY);

        if (jumping)
        {
            rigidBody2D.AddForce(Vector2.up * speed, ForceMode2D.Impulse);
            jumping = false;
        }
    }
       
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(sensorGround.position, radius); 
    }

}

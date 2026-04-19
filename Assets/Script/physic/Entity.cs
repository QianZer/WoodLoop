using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Animator anim;
    public Rigidbody2D rb;
    [Header("Collision info")]
    [SerializeField] protected Transform groundCheckPoint;
    [SerializeField] protected Transform wallCheckPoint_Forward;
    [SerializeField] protected Transform wallCheckPoint_Back;
    [SerializeField] protected float grandCheckDistence;
    [SerializeField] protected float wallCheckDistence_Forward;
    [SerializeField] protected float wallCheckDistence_Back;
    [SerializeField] protected LayerMask whatIsGround;
    [SerializeField] protected LayerMask whatIsWall;
    public bool isGrounded;
    public bool isWalledRight;
    public bool isWalledLeft;

    public float facingDir = 1;
    public bool facingRight = true;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    protected virtual void CollisionChecks()
    {
        isGrounded = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, grandCheckDistence, whatIsGround);
        isWalledRight = Physics2D.Raycast(wallCheckPoint_Forward.position, Vector2.right, wallCheckDistence_Forward, whatIsWall);
        isWalledLeft = Physics2D.Raycast(wallCheckPoint_Back.position, Vector2.right, wallCheckDistence_Back, whatIsWall);
    }
    public virtual void Flip()
    {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheckPoint.position, new Vector3(groundCheckPoint.position.x, groundCheckPoint.position.y - grandCheckDistence));
        Gizmos.DrawLine(wallCheckPoint_Forward.position, new Vector3(wallCheckPoint_Forward.position.x + wallCheckDistence_Forward, wallCheckPoint_Forward.position.y));
        Gizmos.DrawLine(wallCheckPoint_Back.position, new Vector3(wallCheckPoint_Back.position.x + wallCheckDistence_Back, wallCheckPoint_Back.position.y));
    }
}

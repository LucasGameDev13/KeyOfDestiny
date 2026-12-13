
using System;
using UnityEngine;

public class EntityCollisionController : MonoBehaviour
{
    protected EntityController entityController;

    [SerializeField] protected Transform groundCheckPoint;
    [SerializeField][Range(0,10)] protected float groundCheckDistance = 1.4f;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField, ReadOnly]protected bool isGrounded;

    [SerializeField] protected Transform wallCheckPoint;
    [SerializeField][Range(0,10)] protected float wallCheckDistance = 0.5f;
    [SerializeField] protected LayerMask wallLayer;
    [SerializeField, ReadOnly] protected bool isTouchingWall;


    #region Properties
    public bool IsGrounded { get { return isGrounded; } }
    public bool IsTouchingWall { get { return isTouchingWall; } }
    #endregion

    protected virtual void Awake()
    {
        entityController = GetComponent<EntityController>();
    }

    protected virtual void FixedUpdate()
    {
        CheckGrounded();

        CheckTouchingWall();
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, groundCheckDistance, groundLayer); 
    }

    private void CheckTouchingWall()
    {
        isTouchingWall = Physics2D.Raycast(wallCheckPoint.position, Vector2.right * entityController.MovementController.FacingDir, wallCheckDistance, wallLayer);
    }


    protected virtual void OnDrawGizmosSelected()
    {
        if(entityController == null) { return; }
 
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);
        }

        if (wallCheckPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheckPoint.position, wallCheckPoint.position + Vector3.right * entityController.MovementController.FacingDir * wallCheckDistance);
        }
    }
}

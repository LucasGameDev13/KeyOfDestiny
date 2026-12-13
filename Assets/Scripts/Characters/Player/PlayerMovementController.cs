using UnityEngine;

public class PlayerMovementController : EntityMovementController
{
    [SerializeField][Range(0f, 1f)] private float jumpSpeedMultiplier = 1f;
    [SerializeField] private float jumpSpeed = 10f;

    protected override void Awake()
    {
        base.Awake();
    }


    public void SetJump()
    {
        rigidBody.AddForce(new Vector2(rigidBody.linearVelocity.x,jumpSpeed * jumpSpeedMultiplier), ForceMode2D.Impulse);
    }

}

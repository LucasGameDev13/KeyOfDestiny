using UnityEngine;

public class EntityMovementController : MonoBehaviour
{
   
    protected Rigidbody2D rigidBody;

    [SerializeField][Range(0f, 1f)] private float movementSpeedMultiplier = 1f;

    [SerializeField] private float movementSpeed = 5f;

    private int facingDir = 1;

    private bool isRightFacing = true;

    #region Properties
    public Rigidbody2D RigidBody { get { return rigidBody; } }
    public float MovementSpeedMultiplier { get { return movementSpeedMultiplier; } set { movementSpeedMultiplier = value; } }
    public int FacingDir { get { return facingDir; } }
    public bool IsRightFacing { get { return isRightFacing; } }
    #endregion

    protected virtual void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    public virtual void SetMovement(float _horizontalMovementValue)
    {
        HandleFlipCharacter(_horizontalMovementValue);
        SetRigidbody(_horizontalMovementValue);
    }

    public virtual void SetMovement(Vector2 _horizontalMovementValue)
    {
        float horizontalMovement = _horizontalMovementValue.x;
        HandleFlipCharacter(horizontalMovement);
        SetRigidbody(horizontalMovement);

    }

    private void SetRigidbody(float _horizontalMovementValue)
    {
        rigidBody.linearVelocity = new Vector2(_horizontalMovementValue * movementSpeed * movementSpeedMultiplier, rigidBody.linearVelocity.y);
    }

    public void HandleFlipCharacter(float _horizontalMovementValue)
    {
        if (_horizontalMovementValue > 0 && !isRightFacing)
        {
            FlipCharacter();
        }
        else if(_horizontalMovementValue < 0 && isRightFacing)
        {
            FlipCharacter();
        }
    }

    private void FlipCharacter()
    {
        facingDir *= -1;
        isRightFacing = !isRightFacing;
        transform.Rotate(0f, 180f, 0f);
    }
}

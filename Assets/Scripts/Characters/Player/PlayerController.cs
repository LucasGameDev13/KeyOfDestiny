using UnityEngine;

public class PlayerController : EntityController
{
    private PlayerInputController playerInput;
    private PlayerMovementController playerMovement;
    private PlayerCollisionController playerCollision;
    private PlayerAnimatorController playerAnimator;
    private PlayerStatesController playerStates;

    public PlayerInputController PlayerInput { get { return playerInput; } }
    public PlayerMovementController PlayerMovement { get { return playerMovement; } }
    public PlayerCollisionController PlayerCollision { get { return playerCollision; } }
    public PlayerAnimatorController PlayerAnimator { get { return playerAnimator; } }
    public PlayerStatesController PlayerStates { get { return playerStates; } }

    protected override void Awake()
    {
        base.Awake();
        playerInput = GetComponent<PlayerInputController>();
        playerMovement = GetComponent<PlayerMovementController>();
        playerCollision = GetComponent<PlayerCollisionController>();
        playerAnimator = GetComponentInChildren<PlayerAnimatorController>();
        playerStates = GetComponent<PlayerStatesController>();
    }
}

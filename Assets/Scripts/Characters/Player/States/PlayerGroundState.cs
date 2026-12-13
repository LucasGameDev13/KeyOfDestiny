using UnityEngine;

public class PlayerGroundState : PlayerStates
{
    protected bool isGrounded;
    protected bool isTouchingWall;
    protected bool isMoving;

    protected bool isBlockedByWall
    {
        get
        {
            float movementInputX = playerController.PlayerInput.MovementInput.x;
            int facingDir = playerController.PlayerMovement.FacingDir;
            bool isPushingAgainstWall = Mathf.Abs(movementInputX) > 0.01f && Mathf.Sign(movementInputX) == facingDir;
            return isTouchingWall && isPushingAgainstWall;
        }
    }

    public PlayerGroundState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
        
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        isGrounded = playerController.PlayerCollision.IsGrounded;

        isTouchingWall = playerController.PlayerCollision.IsTouchingWall;

        isMoving = playerController.PlayerInput.MovementInput != Vector2.zero;

        if (!isGrounded)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerFall);
            return;
        }

        if(isGrounded && playerController.PlayerInput.JumpInput)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerJump);
            return;
        }
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
        base.OnExit();
    }
}

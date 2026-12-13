using UnityEngine;

public class PlayerAirState : PlayerStates
{
    protected float defaultMovementSpeedMultiplier;
    protected bool isGrounded;

    public PlayerAirState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
        defaultMovementSpeedMultiplier = playerController.PlayerMovement.MovementSpeedMultiplier;
        playerController.PlayerMovement.MovementSpeedMultiplier = 0.8f;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        isGrounded = playerController.PlayerCollision.IsGrounded;
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        playerController.PlayerMovement.SetMovement(playerController.PlayerInput.MovementInput);
    }
    public override void OnExit()
    {
        base.OnExit();
        playerController.PlayerMovement.MovementSpeedMultiplier = defaultMovementSpeedMultiplier;
    }
}

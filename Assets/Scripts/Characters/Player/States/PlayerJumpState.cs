using UnityEngine;

public class PlayerJumpState : PlayerAirState
{
    public PlayerJumpState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.PlayerMovement.SetJump();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if(playerRigidBody.linearVelocity.y < 0)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerFall);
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

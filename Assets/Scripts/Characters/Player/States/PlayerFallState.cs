using UnityEngine;

public class PlayerFallState : PlayerAirState
{
    public PlayerFallState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if(isGrounded)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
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

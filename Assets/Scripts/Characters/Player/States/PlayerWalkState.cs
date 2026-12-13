using UnityEngine;

public class PlayerWalkState : PlayerGroundState
{
    public PlayerWalkState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (!isMoving || isBlockedByWall)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerIdle);
            return;
        }
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        playerController.PlayerMovement.SetMovement(playerController.PlayerInput.MovementInput);
    }


    public override void OnExit()
    {
        base.OnExit();
    }
}

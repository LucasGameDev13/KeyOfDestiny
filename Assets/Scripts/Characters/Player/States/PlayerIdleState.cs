using UnityEngine;

public class PlayerIdleState : PlayerGroundState
{


    public PlayerIdleState(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName, _playerController)
    {

    }

    public override void OnEnter()
    {
        base.OnEnter();

        playerController.MovementController.SetMovement(Vector2.zero);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        if (isMoving && isGrounded && !isBlockedByWall)
        {
            ChangeStateTo(playerController.PlayerStates.PlayerWalk);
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

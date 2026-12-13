using UnityEngine;

public class PlayerStates : StateController
{
    protected PlayerController playerController;
    protected Rigidbody2D playerRigidBody;
    protected Animator playerAnimator;

    public PlayerStates(StateMachineController _stateMachineController, string _animBoolName, PlayerController _playerController) : base(_stateMachineController, _animBoolName)
    {
        playerController = _playerController;

        playerRigidBody = playerController.PlayerMovement.RigidBody;

        playerAnimator = playerController.PlayerAnimator.Animator;
    }

    public override void OnEnter()
    {
        base.OnEnter();
       
        playerAnimator.SetBool(animBoolName, true);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        playerAnimator.SetFloat("yVelocity", playerRigidBody.linearVelocity.y);

        
    }


    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
        base.OnExit();
        playerAnimator.SetBool(animBoolName, false);
    }

    public void ChangeStateTo(PlayerStates _newState)
    {
        stateMachineController.OnChangeState(_newState);
    }
}

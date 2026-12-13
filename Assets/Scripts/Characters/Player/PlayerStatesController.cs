using UnityEngine;

public class PlayerStatesController : EntityStatesController
{
    private PlayerController playerController;

    private PlayerIdleState playerIdle;
    private PlayerWalkState playerWalk;
    private PlayerJumpState playerJump;
    private PlayerFallState playerFall;

    #region Properties
        public PlayerIdleState PlayerIdle { get { return playerIdle; } }
        public PlayerWalkState PlayerWalk { get { return playerWalk; } }
        public PlayerJumpState PlayerJump { get { return playerJump; } }
        public PlayerFallState PlayerFall { get { return playerFall; } }
    #endregion

    protected override void Awake()
    {
        
        base.Awake();
        
        playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        playerIdle = new PlayerIdleState(stateMachineController, "Idle", playerController);
        playerWalk = new PlayerWalkState(stateMachineController, "Walk", playerController);
        playerJump = new PlayerJumpState(stateMachineController, "Jump", playerController);
        playerFall = new PlayerFallState(stateMachineController, "Jump", playerController);

        stateMachineController.OnInitializeState(playerIdle);
    }
}

using UnityEngine;

public class EntityStatesController : MonoBehaviour
{
    protected StateMachineController stateMachineController;

    #region Properties
    public StateMachineController StateMachineController => stateMachineController;
    #endregion


    protected virtual void Awake()
    {
        stateMachineController = new StateMachineController();
    }

    protected virtual void Update()
    {
        stateMachineController.OnUpdateState();
    }

    protected virtual void FixedUpdate()
    {
        stateMachineController.OnFixedUpdateState();
    }
}

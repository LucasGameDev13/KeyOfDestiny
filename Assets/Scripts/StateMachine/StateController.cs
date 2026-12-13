using UnityEngine;

public class StateController
{
    protected StateMachineController stateMachineController;
    protected string animBoolName;
    protected float stateTimer;
    protected bool toggleStateOff;

    public StateController(StateMachineController _stateMachineController, string _animBoolName)
    {
        stateMachineController = _stateMachineController;
        animBoolName = _animBoolName;
    }

    public virtual void OnEnter()
    {

    }

    public virtual void OnUpdate()
    {
        stateTimer -= Time.deltaTime;
    }

    public virtual void OnFixedUpdate()
    {

    }

    public virtual void OnExit()
    {

    }

    public void ToggleStateOff()
    {
        toggleStateOff = true;
    }
}

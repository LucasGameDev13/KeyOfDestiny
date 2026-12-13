using UnityEngine;

public class StateMachineController
{
    public StateController CurrentState { get; set; }
    private bool isStateMachineActive = true;

    public void OnInitializeState(StateController _currentState)
    {
        CurrentState = _currentState;
        CurrentState.OnEnter();
    }

    public void OnUpdateState()
    {
        CurrentState.OnUpdate();
    }

    public void OnFixedUpdateState()
    {
        CurrentState.OnFixedUpdate();
    }

    public void OnChangeState(StateController _currentState)
    {
        if (!isStateMachineActive) return;
        CurrentState.OnExit();
        CurrentState = _currentState;
        CurrentState.OnEnter();
    }

    public void TurnStateMachineOff()
    {
        isStateMachineActive = false;
    }

    public void ToggleStateOff()
    {
        CurrentState.ToggleStateOff();
    }
}

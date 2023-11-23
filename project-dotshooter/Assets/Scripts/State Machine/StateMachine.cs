using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateMachine<EState> : MonoBehaviour where EState : Enum
{
    protected Dictionary<EState, BaseState<EState>> States = new Dictionary<EState, BaseState<EState>>();
    protected BaseState<EState> CurrentState;

    protected bool IsTransitioningState = false;
    
    private void Start()
    {
        CurrentState.EnterState();
    }
    private void Update()
    {
        EState nextStateKey = CurrentState.GetNextState();
        if (!IsTransitioningState && nextStateKey.Equals(CurrentState.StateKey))
        {
            //Debug.Log("State Machine updating state.");
            CurrentState.UpdateState();
        }
        else if (!IsTransitioningState)
        {
            //Debug.Log("State Machine transitioning state");
            TransitionToState(nextStateKey);
        }
    }
    public void TransitionToState(EState stateKey)
    {
        IsTransitioningState = true;
        CurrentState.ExitState();
        CurrentState = States[stateKey];
        CurrentState.EnterState();
        IsTransitioningState = false;
    }

    public void OnCollisionEnter2D(Collision2D col)
    {
        CurrentState.OnCollisionEnter2D(col);
    }

    public void OnCollisionStay2D(Collision2D col)
    {
        CurrentState.OnCollisionStay2D(col);
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        CurrentState.OnCollisionExit2D(col);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        CurrentState.OnTriggerEnter2D(col);
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        CurrentState.OnTriggerStay2D(col);
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        CurrentState.OnTriggerExit2D(col);
    }


}

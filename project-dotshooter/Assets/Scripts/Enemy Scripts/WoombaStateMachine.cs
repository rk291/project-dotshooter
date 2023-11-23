using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoombaStateMachine : StateMachine<WoombaStateMachine.WoombaState>
{
    //public WoombaIdleState woombaIdleState = new WoombaIdleState(WoombaState.Idle);
    [SerializeField] private CharacterMovement woomba;
    public enum WoombaState
    {
        Idle,
        Walk
    }

    private void Awake()
    {
        States.Add(WoombaState.Idle, new WoombaIdleState(WoombaState.Idle, woomba));
        States.Add(WoombaState.Walk, new WoombaWalkState(WoombaState.Walk, woomba));
        CurrentState = States[WoombaState.Idle];
    }
}

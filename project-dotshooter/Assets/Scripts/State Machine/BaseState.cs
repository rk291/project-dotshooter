using UnityEngine;
using System;

public abstract class BaseState<EState> where EState : Enum 
{

    public BaseState(EState key) 
    {
        StateKey = key;
    }

    public EState StateKey { get; private set; }
    public abstract void EnterState();
    public abstract void ExitState();
    public abstract void UpdateState();
    public abstract EState GetNextState(); // return the next state's value IF the current state is done doing its thing and is ready to transition, otherwise just return the current state's value
                                           // perhaps this is a good thing since I can potentially have multiple transition paths in this single method
    public abstract void OnCollisionEnter2D(Collision2D col);
    public abstract void OnCollisionStay2D(Collision2D col);
    public abstract void OnCollisionExit2D(Collision2D col);
    public abstract void OnTriggerEnter2D(Collider2D col);
    public abstract void OnTriggerStay2D(Collider2D col);
    public abstract void OnTriggerExit2D(Collider2D col);
}

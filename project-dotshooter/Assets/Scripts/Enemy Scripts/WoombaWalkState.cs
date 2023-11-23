using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoombaWalkState : BaseState<WoombaStateMachine.WoombaState>
{
    private float waitTimer = 4;
    private float stopWalk;
    private int direction = 1;
    CharacterMovement woomba;
    public WoombaWalkState(WoombaStateMachine.WoombaState state, CharacterMovement woomba) : base(state) 
    {
        this.woomba = woomba;
    }

    public override void EnterState()
    {
        stopWalk = Time.time + waitTimer;
        direction = Random.Range(0, 2);
        if (direction == 0)
            direction = -1;
    }
    public override void UpdateState()
    {
        woomba.Move(direction);
    }
    public override void ExitState()
    {

    }

    public override WoombaStateMachine.WoombaState GetNextState()
    {
        if (stopWalk <= Time.time) // Transtion to Idle state
            return WoombaStateMachine.WoombaState.Idle;
        else // Stay here
            return WoombaStateMachine.WoombaState.Walk;
    }

    public override void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.layer == 7)
            direction *= -1;

        if (col.gameObject.CompareTag("Player"))
        {
            CharacterMovement playerMovement = col.gameObject.GetComponent<CharacterMovement>();

            float xDir = 0.0f;
            if(col.transform.position.x >= woomba.transform.position.x) // Player is to the RIGHT of this object
                xDir = -1;
            else //Player is to the LEFT of this object
                xDir = 1;

            float yDir = 0.0f;
            if (col.transform.position.y >= woomba.transform.position.y) //Player is ABOVE this object
                yDir = -1;
            else //Player is BELOW this object
                yDir = 1;

            woomba.Knockback(xDir, yDir, 4, 4);
            playerMovement.Knockback(-xDir, -yDir, 4, 4);
        }
    }

    public override void OnCollisionStay2D(Collision2D col)
    {

    }

    public override void OnCollisionExit2D(Collision2D col)
    {

    }

    public override void OnTriggerEnter2D(Collider2D col)
    {

    }

    public override void OnTriggerExit2D(Collider2D col)
    {

    }

    public override void OnTriggerStay2D(Collider2D col)
    {

    }

}
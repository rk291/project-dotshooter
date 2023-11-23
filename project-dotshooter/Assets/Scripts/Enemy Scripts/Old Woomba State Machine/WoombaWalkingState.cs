using UnityEngine;

public class WoombaWalkingState// : WoombaBaseState
{
    /*
    private float waitTimer = 4;
    private float stopWalk;
    private int direction = 1;
    public override void EnterState(WoombaStateManager woomba)
    {
        Debug.Log("Woomba: Walking.");
        direction = Random.Range(0, 2);
        if (direction == 0)
            direction = -1;
        stopWalk = Time.time + waitTimer;
    }
    public override void UpdateState(WoombaStateManager woomba, CharacterMovement movement)
    {
        if (stopWalk <= Time.time)
            woomba.SwitchState(woomba.IdlingState);
    }
    public override void FixedUpdateState(WoombaStateManager woomba, CharacterMovement movement)
    {
        movement.Move(direction);
    }
    public override void OnCollisionEnter2D(WoombaStateManager woomba, CharacterMovement movement, Collision2D col)
    {
        if (col.gameObject.layer == 7)
            direction *= -1;

        if (col.gameObject.CompareTag("Player"))
        {
            CharacterMovement playerMovement = col.gameObject.GetComponent<CharacterMovement>();
            //CharacterStats playerStats = col.gameObject.GetComponent<CharacterStats>();

            float xDir = 0.0f;
            if (col.transform.position.x >= woomba.transform.position.x) //Player is to the RIGHT of this object
                xDir = -1;
            else //Player is to the LEFT of this object
                xDir = 1;

            float yDir = 0.0f;
            if (col.transform.position.y >= woomba.transform.position.y) //Player is ABOVE this object
                yDir = -1;
            else //Player is BELOW this object
                yDir = 1;

            movement.Knockback(xDir, yDir, 4, 4);
            playerMovement.Knockback(-xDir, -yDir, 4, 4);
            //playerStats.DealDamage(5);
        }
    }
    */
}

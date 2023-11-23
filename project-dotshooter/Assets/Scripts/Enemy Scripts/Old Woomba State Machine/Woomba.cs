using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Woomba : MonoBehaviour
{
    [SerializeField] private CharacterMovement movement;
    private int direction = 1;

    void Update()
    {
        movement.Move(direction);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.layer == 7)
            direction *= -1;

        if (col.gameObject.CompareTag("Player"))
        {
            CharacterMovement playerMovement = col.gameObject.GetComponent<CharacterMovement>();
            //CharacterStats playerStats = col.gameObject.GetComponent<CharacterStats>();

            float xDir = 0.0f;
            if (col.transform.position.x >= transform.position.x) //Player is to the RIGHT of this object
                xDir = -1;
            else //Player is to the LEFT of this object
                xDir = 1;

            float yDir = 0.0f;
            if (col.transform.position.y >= transform.position.y) //Player is ABOVE this object
                yDir = -1;
            else //Player is BELOW this object
                yDir = 1;

            movement.Knockback(xDir, yDir, 4, 4);
            playerMovement.Knockback(-xDir, -yDir, 4, 4);
            //playerStats.DealDamage(5);
        }
    }
}
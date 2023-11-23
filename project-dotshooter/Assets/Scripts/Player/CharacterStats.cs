using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterStats : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int MAX_HEALTH;

    private void Start()
    {
        health = MAX_HEALTH;
    }
    public void DealDamage(int damage)
    {
        if(health - damage <= 0)
        {
            health = 0;
            Debug.Log("Character has died.");
        }
        else
        {
            health -= damage;
        }
    }
}

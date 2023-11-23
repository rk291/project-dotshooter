using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    //Ground Movement
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 10.0f;

    private void FixedUpdate()
    {
        if(Input.GetAxis("Horizontal") != 0)
            Move();
    }

    private void Move()
    {
        _rigidbody2D.velocity = new Vector2(Input.GetAxis("Horizontal") * _moveSpeed * Time.fixedDeltaTime, _rigidbody2D.velocity.y);
    }
}

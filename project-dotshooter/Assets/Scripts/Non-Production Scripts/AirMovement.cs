using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _jumpForce = 10.0f;
    [SerializeField] private float _fallSpeedMultiplier = 2.5f;
    private bool _jumpRequest = false;

    private void Update()
    {
        if (Input.GetButtonDown("Jump") && _jumpRequest == false)
            _jumpRequest = true;
    }

    void FixedUpdate()
    {
        if(_jumpRequest == true)
        {
            Jump();
            _jumpRequest = false;
        }
        CalculateFallPhysics();
    }

    void Jump()
    {
        _rigidbody2D.velocity = new Vector2(_rigidbody2D.velocity.x, 0.0f);
        _rigidbody2D.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
    }


    private void CalculateFallPhysics()
    {
        if (_rigidbody2D.velocity.y < 0)
            _rigidbody2D.velocity += Vector2.up * Physics2D.gravity.y * (_fallSpeedMultiplier) * Time.fixedDeltaTime;
    }
}

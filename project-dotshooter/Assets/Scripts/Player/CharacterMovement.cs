using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    //Horizontal Movement
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 10.0f;
    private Vector2 currentVelocity;
    private Vector2 smoothVelocity;
    [SerializeField] private float velocitySmoothingTime = 0.2f;

    //Jump
    [SerializeField] private float _jumpForce = 10.0f;
    [SerializeField] private float _fallSpeedMultiplier = 2.5f;

    //Ground Detection
    [SerializeField] private BoxCollider2D _groundCheck;
    [SerializeField] private LayerMask _groundLayers;

    //Knockback
    [SerializeField] private float KBForce; //Harshness of knockback
    [SerializeField] private float KBCounter; //How long the Knockback effect lasts
    [SerializeField] private float KBTotalTime; //Howlong effects lasts altogether

    [SerializeField] private bool KnockFromRight; //Direction of hit

    private bool lockMovement = false;

    private void FixedUpdate()
    {
        CalculateFallPhysics();
    }

    public void Move(float direction)
    {
        if (KBCounter <= 0)
        {
            Vector2 newDirection = new Vector2(direction, 0);
            currentVelocity = Vector2.SmoothDamp(currentVelocity, newDirection, ref smoothVelocity, velocitySmoothingTime);
            _rigidbody2D.velocity = new Vector2(currentVelocity.x * _moveSpeed * Time.fixedDeltaTime, _rigidbody2D.velocity.y);
        }
        else
        {
            KBCounter -= Time.deltaTime;
        }
    }

    public void Jump()
    {
        if (IsGrounded())
        {
            _rigidbody2D.velocity = new Vector2(_rigidbody2D.velocity.x, 0.0f);
            _rigidbody2D.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        }
    }

    //negative velocity = falling
    //positive velocity = ascending
    //zero velocity = still
    private void CalculateFallPhysics()
    {
        if (!IsGrounded())
        {
            if(_rigidbody2D.velocity.y < 0) //FALLING
                _rigidbody2D.velocity += Vector2.up * Physics2D.gravity.y * _fallSpeedMultiplier * Time.fixedDeltaTime;
            else //ASCENDING
                _rigidbody2D.velocity += Vector2.up * Physics2D.gravity.y * Time.fixedDeltaTime;
        }
    }

    public bool IsGrounded()
    {
        return Physics2D.BoxCast(_groundCheck.bounds.center, _groundCheck.bounds.size, 0, Vector2.down, 0.1f, _groundLayers);
    }

    public void FaceDirection(int direction)
    {
        Vector3 newRotation = new Vector3(transform.rotation.x, direction > 0 ? 0 : 180, transform.rotation.z);
        transform.rotation = Quaternion.Euler(newRotation);
    }


    //Knockback stuff
    public void Knockback(float xDirection, float yDirection)
    {
        KBCounter = KBTotalTime;
        ResetVelocity();
        _rigidbody2D.AddForce(new Vector2(1 * 0.2f * xDirection, 1 * 0.2f * yDirection), ForceMode2D.Impulse);
    }

    public void Knockback(float xDirection, float yDirection, float horizontalForce, float verticalForce)
    {
        KBCounter = KBTotalTime;
        ResetVelocity();
        _rigidbody2D.AddForce(new Vector2(1 * horizontalForce * xDirection, 1 * verticalForce * yDirection), ForceMode2D.Impulse);
    }

    private void ResetVelocity()
    {
        _rigidbody2D.velocity = new Vector2(0, 0);
    }

    public bool IsKnockback()
    {
        return KBCounter > 0;
    }
}
public struct KnockbackDirection
{
    public float x;
    public float y;
    public KnockbackDirection(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
}
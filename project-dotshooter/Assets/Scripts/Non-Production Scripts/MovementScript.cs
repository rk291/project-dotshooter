using UnityEngine;
using UnityEngine.InputSystem;

public class MovementScript : MonoBehaviour
{

    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 40;
    
    void Update()
    {
        var keyboard = Keyboard.current;
        if(keyboard == null)
        {
            Debug.Log("No gamepad found.");
            return;
        }
        if (keyboard.aKey.wasPressedThisFrame)
            Debug.Log("LOL");
    }

    private void Move()
    {
        _rigidbody2D.velocity = new Vector2(Input.GetAxisRaw("Horizontal") * _moveSpeed * Time.fixedDeltaTime, _rigidbody2D.velocity.y);
    }
}

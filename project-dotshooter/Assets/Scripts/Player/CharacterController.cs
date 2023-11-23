using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterController : MonoBehaviour
{
    [SerializeField] private CharacterMovement _character;
    [SerializeField] private Gun _gun;
    private PlayerController _controls;

    private void Awake()
    {
        _controls = new PlayerController();
    }

    private void Update()
    {
        //Ground Movement
        float input = _controls.CharacterControls.Movement.ReadValue<float>();
        if(_controls.CharacterControls.Movement.WasPerformedThisFrame())
            _character.FaceDirection((int)input);
        _character.Move(input);

        //Jumping
        if (_controls.CharacterControls.Jump.WasPerformedThisFrame())
            _character.Jump();

        //Shooting
        if (_controls.CharacterControls.Shoot.WasPerformedThisFrame())
            _gun.Shoot();


        //Reseting the game
        Keyboard keyboard = Keyboard.current;
        if (keyboard.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

}

using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    private const float Gravity = 9.8f;

    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _rotateSpeed = 10f;
    [SerializeField] private float _jumpHeight = 2f;

    private CharacterController _characterController;
    private Animator _animator;
    private Camera _mainCamera;
    private float _verticalVelocity = 0f;

    protected void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _mainCamera = Camera.main;
    }

    protected void Update()
    {
        float horizontalInput = 0f;
        float verticalInput = 0f;

        if (Keyboard.current.aKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed) horizontalInput = 1f;
        if (Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        if (Keyboard.current.sKey.isPressed) verticalInput = -1f;
        if (Keyboard.current.wKey.isPressed) verticalInput = 1f;
        if (Keyboard.current.downArrowKey.isPressed) verticalInput = -1f;
        if (Keyboard.current.upArrowKey.isPressed) verticalInput = 1f;

        var forward = _mainCamera.transform.forward;
        var right = _mainCamera.transform.right;
        forward.y = 0;
        right.y = 0;
        forward = forward.normalized;
        right = right.normalized;

        var cameraRelativeMovement = (verticalInput * forward) + (horizontalInput * right);

        Rotate(cameraRelativeMovement);
        Move(cameraRelativeMovement);
        Animate(cameraRelativeMovement);
    }

    private void Rotate(Vector3 moveDirection)
    {
        if (moveDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(moveDirection),
                Time.deltaTime * _rotateSpeed);
        }
    }

    private void Move(Vector3 moveDirection)
    {
        moveDirection *= _speed;

        // Гравитация и прыжок
        if (_characterController.isGrounded)
        {
            if (_verticalVelocity < 0) _verticalVelocity = -2f;
        }
        _verticalVelocity -= Gravity * Time.deltaTime;
        moveDirection.y = _verticalVelocity;

        _characterController.Move(moveDirection * Time.deltaTime);
    }

    private void Animate(Vector3 moveDirection)
    {
        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            float vertical = Vector3.Dot(moveDirection.normalized, transform.forward);
            float horizontal = Vector3.Dot(moveDirection.normalized, transform.right);
            _animator.SetFloat("Vertical", vertical);
            _animator.SetFloat("Horizontal", horizontal);
            _animator.SetBool("Jump", !_characterController.isGrounded);
        }
    }

    // Метод для вызова из CharacterJump
    public void RequestJump()
    {
        if (_characterController.isGrounded)
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * 2f * Gravity);
        }
    }
}
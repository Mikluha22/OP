using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterJump : MonoBehaviour
{
    private Animator _animator;
    private CharacterMovement _characterMovement;

    protected void Awake()
    {
        _animator = GetComponent<Animator>();
        _characterMovement = GetComponent<CharacterMovement>();
    }

    protected void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Вызываем прыжок в движении
            _characterMovement?.RequestJump();

            // Управляем анимацией (можно и через параметр Jump в Animator, который уже установлен в CharacterMovement)
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _animator.SetBool("Jump", true);
                // Если нужно сбросить через время, лучше настроить переход в аниматоре
            }
        }
    }
}
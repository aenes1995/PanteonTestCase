using Scripts.ContextSystem;
using Scripts.Player.Input;
using UnityEngine;

public class MovementController : ContextScript
{
    private Transform _playerTransform;
    private Animator _animator;
    private IPlayerInputReceiver _inputReceiver;

    private float _moveSpeed;

    public MovementController(Transform playerTransform, Animator animator, IPlayerInputReceiver inputReceiver, float moveSpeed) : base(true)
    {
        _playerTransform = playerTransform;
        _animator = animator;
        _inputReceiver = inputReceiver;
        _moveSpeed = moveSpeed;
    }

    public override void Update()
    {
        Vector2 inputVector = _inputReceiver.GetCurrentInput();

        if (inputVector.magnitude <= 0.1)
        {
            _animator.SetBool("_isMoving", false);
            return;
        }
        
        _animator.SetBool("_isMoving", true);
        
        // Vector3 moveVector = inputVector.normalized * (_moveSpeed * Time.deltaTime);
        Vector3 directionVector = new Vector3(inputVector.x, 0, inputVector.y);
        Vector3 moveVector = (_moveSpeed * Time.deltaTime) * directionVector;

        _playerTransform.position += moveVector;
        _playerTransform.forward = directionVector;
    }
}

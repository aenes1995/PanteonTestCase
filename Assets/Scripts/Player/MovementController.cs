using Scripts.ContextSystem;
using Scripts.Player.Input;
using Scripts.Utilities;
using UnityEngine;

public class MovementController : ContextScript
{
    private Transform _playerTransform;
    private Animator _animator;
    private IPlayerInputReceiver _inputReceiver;

    private float _moveSpeed;

    private const string ANIMATOR_PARAM_IS_MOVING = "_isMoving";

    public MovementController(Transform playerTransform, Animator animator, IPlayerInputReceiver inputReceiver, float moveSpeed) : base(true)
    {
        _playerTransform = playerTransform;
        _animator = animator;
        _inputReceiver = inputReceiver;
        _moveSpeed = moveSpeed;
    }
    
    public static Vector3 GetCameraRelativeDirection(Vector2 input, Transform cameraTransform)
    {
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight   = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 direction =
            camForward * input.y +
            camRight   * input.x;

        return direction.normalized;
    }


    public override void Update()
    {
        Vector2 inputVector = _inputReceiver.GetCurrentInput();

        if (inputVector.magnitude <= 0.1)
        {
            _animator.SetBool(ANIMATOR_PARAM_IS_MOVING, false);
            return;
        }
        
        // Vector3 moveVector = inputVector.normalized * (_moveSpeed * Time.deltaTime);
        // Vector3 directionVector = new Vector3(inputVector.x, 0, inputVector.y);

        Vector3 directionVector = GetCameraRelativeDirection(inputVector, Camera.main.transform);
        Vector3 moveVector = (_moveSpeed * Time.deltaTime) * directionVector;

        Vector3 targetPosition = _playerTransform.position + moveVector;
        
        _animator.SetBool(ANIMATOR_PARAM_IS_MOVING, true);

        if (Utilities_NavMesh.IsPositionOnNavMesh(targetPosition))
        {
            _playerTransform.position = targetPosition;
        }
        
        // _playerTransform.position = targetPosition;
        _playerTransform.forward = directionVector;
    }
}

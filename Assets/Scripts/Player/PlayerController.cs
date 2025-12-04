using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Player.Input;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerController : ContextScript
    {
        private MovementController _movement;
        private IPlayerInputReceiver _inputReceiver;
        private Transform _playerTransform;
        private AreaLinkDetector _areaLinkDetector;

        private bool _inLinkTransition;

        public PlayerController(
            MovementController movement,
            IPlayerInputReceiver inputReceiver,
            Transform playerTransform,
            AreaLinkDetector areaLinkDetector) : base(true)
        {
            _movement = movement;
            _inputReceiver = inputReceiver;
            _playerTransform = playerTransform;
            _areaLinkDetector = areaLinkDetector;
        }
        
        public static Vector2 GetCameraRelativeDirection(Vector2 input, Transform cameraTransform)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

            camForward.y = 0f;
            camRight.y = 0f;

            camForward.Normalize();
            camRight.Normalize();

            Vector3 direction =
                camForward * input.y +
                camRight * input.x;

            Vector2 dir = new Vector2(direction.x, direction.z);

            return dir;
        }

        public override void Update()
        {
            if (_inLinkTransition)
                return;

            if (_areaLinkDetector.CurrentLink != null)
            {
                UseAreaLink(_areaLinkDetector.CurrentLink);
                return;
            }

            Vector2 inputVector = _inputReceiver.GetCurrentInput();
            Vector2 cameraRelativeInput = GetCameraRelativeDirection(inputVector, Camera.main.transform);
            
            _movement.Move(cameraRelativeInput);
        }

        private void UseAreaLink(AreaLink link)
        {
            if (_inLinkTransition)
                return;

            _inLinkTransition = true;

            _playerTransform.DOMove(link.End.position, 0.6f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    _inLinkTransition = false;
                });
        }
    }
}
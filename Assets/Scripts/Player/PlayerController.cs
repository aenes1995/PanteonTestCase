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
        private Sequence _sequence;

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
            {
                _movement.Stop();
                return;
            }

            if (_areaLinkDetector.CurrentLink != null)
            {
                UseAreaLink(_areaLinkDetector.CurrentLink);
                return;
            }

            Vector2 inputVector = _inputReceiver.GetCurrentInput();
            Vector2 cameraRelativeInput = GetCameraRelativeDirection(inputVector, Camera.main.transform);
            
            _movement.Move(cameraRelativeInput);
        }

        // TODO: ELIMINATE CODE DUPLICATION - AreaLinkHandler
        private void UseAreaLink(AreaLink currentLink)
        {
            if (_inLinkTransition)
                return;

            _inLinkTransition = true;
            
            _movement.Stop();
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            Vector3 end = new Vector3(currentLink.End.position.x, 0, currentLink.End.position.z);
            Vector3 start = new Vector3(currentLink.Start.position.x, 0, currentLink.Start.position.z);

            Vector3 dir = (end - start).normalized;
            
            var rotation = Quaternion.LookRotation(dir);
            
            _playerTransform.DOMove(currentLink.End.position, 1.5f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    _inLinkTransition = false;
                });
            
            _sequence.Append(_playerTransform.DOMove(currentLink.End.position, 1.5f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    _inLinkTransition = false;
                }));

            _sequence.Join(_playerTransform.DORotateQuaternion(rotation, 0.2f).SetEase(Ease.InOutSine));
        }
    }
}
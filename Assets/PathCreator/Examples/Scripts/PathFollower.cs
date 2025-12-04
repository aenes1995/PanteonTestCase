using UnityEngine;

namespace PathCreation.Examples
{
    // Moves along a path at constant speed.
    // Depending on the end of path instruction, will either loop, reverse, or stop at the end of the path.
    public class PathFollower : MonoBehaviour
    {
        [Min(0.01f)][SerializeField] private float _speed = 5;
        [Min(0.01f)][SerializeField] private float _minSpeed;

        [SerializeField] private AnimationCurve _speedCurve;
        
        [SerializeField] private PathCreator _pathCreator;
        [SerializeField] private EndOfPathInstruction _endOfPathInstruction;
        
        private float _distanceTravelled;
        
        public float CurrentSpeed { get; private set; }

        void Start() {
            if (_pathCreator != null)
            {
                // Subscribed to the pathUpdated event so that we're notified if the path changes during the game
                _pathCreator.pathUpdated += OnPathChanged;
            }
        }

        void Update()
        {
            if (_pathCreator != null)
            {
                float curPos = _distanceTravelled % _pathCreator.path.length;
                float distRatio = curPos / _pathCreator.path.length;
                CurrentSpeed = _speed * _speedCurve.Evaluate(distRatio);
                CurrentSpeed = Mathf.Clamp(CurrentSpeed, _minSpeed, float.MaxValue);
                
                _distanceTravelled += CurrentSpeed * Time.deltaTime;
                transform.position = _pathCreator.path.GetPointAtDistance(_distanceTravelled, _endOfPathInstruction);
                transform.rotation = _pathCreator.path.GetRotationAtDistance(_distanceTravelled, _endOfPathInstruction);
            }
        }

        // If the path changes during the game, update the distance travelled so that the follower's position on the new path
        // is as close as possible to its position on the old path
        void OnPathChanged() {
            _distanceTravelled = _pathCreator.path.GetClosestDistanceAlongPath(transform.position);
        }

        public void SetPath(PathCreator pathCreator)
        {
            _pathCreator = pathCreator;
        }
    }
}
using Scripts.ContextSystem;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerWaitingLineProcessor : ContextScript
    {
        private CollisionChecker _waitingLineTrigger { get; }
        [SerializeField] private Transform nextTarget; // stairs ya da next line
        [SerializeField] private float processInterval = 0.5f;

        private CustomerQueue _line;
        private float _timer;

        private bool _isActive = false;

        public CustomerWaitingLineProcessor(CustomerQueue line, CollisionChecker_Unity waitingLineTrigger)
        {
            _line = line;
            _waitingLineTrigger = new CollisionChecker(waitingLineTrigger);

            _waitingLineTrigger.OnTriggerEnter += OnTriggerEnterHook;
            _waitingLineTrigger.OnTriggerExit += OnTriggerExitHook;
        }
        
        public override void Dispose()
        {
            _waitingLineTrigger.OnTriggerEnter -= OnTriggerEnterHook;
            _waitingLineTrigger.OnTriggerExit -= OnTriggerExitHook;
        }
        
        private void OnTriggerEnterHook(Collider collider)
        {
            
        }

        private void OnTriggerExitHook(Collider collider)
        {
            
        }

        public override void Update()
        {
            if (!_isActive) return;
            if (_line == null || _line.Count == 0) return;

            _timer -= Time.deltaTime;
            if (_timer > 0) return;

            _timer = processInterval;

            bool canDequeue = _line.TryDequeue(out var customer);

            if (!canDequeue)
                return;
            
            if (customer == null) 
                return;

            customer.Next(); // senin state sistemi
        }
    }

}
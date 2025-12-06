using System;
using Scripts.ContextSystem;
using Scripts.Physics;
using Scripts.Pooling;
using TMPro;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerPlane : MonoBehaviour
    {
        [field: SerializeField] public Transform CustomerTarget { get; private set; }

        [SerializeField] private int _capacity = 5;
        [SerializeField] private CollisionChecker_Unity _collisionCheckerUnity;
        [SerializeField] private TMP_Text _countText;

        private CollisionChecker _collisionChecker;

        private int _customerCount;

        private GameObjectPool_Customer _gameObjectPoolCustomer;

        private GameObjectPool_Customer _GameObjectPoolCustomer
        {
            get
            {
                if (_gameObjectPoolCustomer == null)
                {
                    Context.Container_Singleton.TryGetObject(out _gameObjectPoolCustomer);
                }

                return _gameObjectPoolCustomer;
            }
        }
        
        private void Awake()
        {
            _collisionChecker = new CollisionChecker(_collisionCheckerUnity);
            _countText.text = _customerCount + "/" + _capacity;

            _collisionChecker.OnTriggerEnter += OnEnter;
        }

        private void OnEnter(Collider obj)
        {
            var customerComponents = obj.GetComponent<CustomerComponents>();

            if (customerComponents != null)
            {
                _GameObjectPoolCustomer.Dealloc(customerComponents.gameObject);
                _customerCount++;

                _countText.text = _customerCount + "/" + _capacity;
            }
        }
        
        private void OnDestroy()
        {
            _collisionChecker.OnTriggerEnter -= OnEnter;
        }
    }
}
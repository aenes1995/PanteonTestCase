using System;
using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.Core;
using Scripts.Physics;
using Scripts.Pooling;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.NPC.Customer
{
    public struct OnAllCustomersTransportedArgs
    {
    }
    
    public class CustomerPlane : MonoBehaviour
    {
        [field: SerializeField] public Transform CustomerTarget { get; private set; }

        [SerializeField] private Transform _airplaneTransform;
        
        [SerializeField] private Transform _startTransform;
        [SerializeField] private Transform _endTransform;

        [SerializeField] private float _duration_1 = 1.5f;
        [SerializeField] private float _duration_2 = 2;

        [SerializeField] private int _capacity = 5;
        [SerializeField] private CollisionChecker_Unity _collisionCheckerUnity;
        [SerializeField] private Text _countText;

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

        private Sequence _sequence;
        
        public bool IsProcessing { get; private set; }

        private OnAllCustomersTransportedArgs _allCustomersTransportedArgsArgs = new();
        
        private void Awake()
        {
            _collisionChecker = new CollisionChecker(_collisionCheckerUnity);
            _countText.text = _customerCount + "/" + _capacity;

            _collisionChecker.OnTriggerEnter += OnEnter;
        }

        private void UpdateText()
        {
            _countText.text = _customerCount + "/" + _capacity;
        }
        
        private void OnEnter(Collider obj)
        {
            if (IsProcessing)
                return;
            
            var customerComponents = obj.GetComponent<CustomerComponents>();

            if (customerComponents != null)
            {
                _GameObjectPoolCustomer.Dealloc(customerComponents.gameObject);
                _customerCount++;
                
                UpdateText();
                
                if (_customerCount >= _capacity)
                {
                    IsProcessing = true;
                    
                    _customerCount = 0;
                    
                    _sequence?.Kill();
                    _sequence = DOTween.Sequence();
                    
                    _sequence.Append(_airplaneTransform.DOMove(_endTransform.position, _duration_1).OnComplete(() =>
                    {
                        UpdateText();
                    }));
                    _sequence.Append(_airplaneTransform.DOMove(_startTransform.position, _duration_2)).OnComplete(() =>
                    {
                        IsProcessing = false;
                        MessageBus.Publish(_allCustomersTransportedArgsArgs);
                    });
                }
            }
        }
        
        private void OnDestroy()
        {
            _collisionChecker.OnTriggerEnter -= OnEnter;
        }
    }
}
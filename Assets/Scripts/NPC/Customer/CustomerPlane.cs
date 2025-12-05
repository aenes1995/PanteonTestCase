using System;
using Scripts.Physics;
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
                // return to pool - dealloc
                customerComponents.gameObject.SetActive(false);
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
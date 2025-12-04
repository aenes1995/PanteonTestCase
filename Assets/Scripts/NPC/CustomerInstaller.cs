using System;
using Scripts.Movement;
using Scripts.Navigation;
using UnityEngine;

namespace Scripts.NPC
{
    public class CustomerInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public GameObject CustomerPrefabRef;
            
            // TODO: Remove later
            public Transform StartPos;
        }

        public CustomerInstaller(GlobalParams globalParams)
        {
            // for test
            
            var obj = GameObject.Instantiate(globalParams.CustomerPrefabRef, globalParams.StartPos.position, Quaternion.identity);
            CustomerComponents customerComponents = obj.GetComponent<CustomerComponents>();

            MovementController movementController = new MovementController(obj.transform, customerComponents.Animator,
                customerComponents.MoveSpeed);

            AreaLinkDetector areaLinkDetector = new AreaLinkDetector(obj.transform);
        }
    }
}
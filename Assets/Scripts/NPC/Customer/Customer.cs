using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class Customer
    {
        public int InstanceID => Instance.GetInstanceID();
        public GameObject Instance;
        public CustomerComponents CustomerComponents;
    }
}
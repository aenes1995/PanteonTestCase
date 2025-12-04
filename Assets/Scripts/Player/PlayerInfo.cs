using UnityEngine;

namespace Scripts.Player
{
    public class PlayerInfo
    {
        public int InstanceID => Instance.GetInstanceID();
        public GameObject Instance;
        public PlayerComponents PlayerComponents;
    }
}
using Scripts.Player;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineComponents : MonoBehaviour
    {
        [field: SerializeField] public Transform ExitPoint { get; private set; }
        [field: SerializeField] public Transform LineStartPoint { get; private set; }
        
        [field: SerializeField] public float Offset { get; private set; }
        
        [field: SerializeField] public int Capacity { get; private set; }
        
        [field: SerializeField] public PlayerDetector PlayerDetector { get; private set; }
    }
}
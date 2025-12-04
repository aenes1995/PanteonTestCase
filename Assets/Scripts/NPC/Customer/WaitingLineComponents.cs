using Scripts.Physics;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineComponents : MonoBehaviour
    {
        [field: SerializeField] public Transform ExitPoint { get; private set; }
        [field: SerializeField] public Transform LineStartPoint { get; private set; }
        
        [field: SerializeField] public float Offset { get; private set; }
        
        [field: SerializeField] public int Capacity { get; private set; }
        
        [field: SerializeField] public CollisionChecker_Unity CollisionChecker_ActivationTrigger { get; private set; }
    }
}
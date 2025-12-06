using Scripts.Collectable;
using Scripts.Stackable;
using Scripts.UnlockableSystem;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerComponents : MonoBehaviour
    {
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }
        
        [field: SerializeField] public ParticleSystem Particle_MoneyFlow { get; private set; }

        [field: SerializeField] public UnlockableDetector UnlockableDetector { get; private set; }
        
        [field: SerializeField] public CollectableDetector CollectableDetector { get; private set; }
        
        [field: SerializeField] public int InitialMoney { get; private set; } = 100;
    }
}
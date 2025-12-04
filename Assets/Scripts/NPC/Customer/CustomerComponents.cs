using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerComponents : MonoBehaviour
    {
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5;

    }
}
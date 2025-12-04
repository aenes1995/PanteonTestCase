using Scripts.Stackable;
using UnityEngine;
using UnityEngine.AI;

namespace Scripts.NPC
{
    public class CustomerComponents : MonoBehaviour
    {
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public NavMeshAgent Agent { get; private set; }
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5;

    }
}
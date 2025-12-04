using Scripts.Stackable;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerComponents : MonoBehaviour
    {
        [field: SerializeField] public Transform RootTransform { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }
    }
}
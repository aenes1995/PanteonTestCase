using Scripts.Stackable;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerComponents : MonoBehaviour
    {
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }
    }
}
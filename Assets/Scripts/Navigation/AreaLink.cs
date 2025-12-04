using UnityEngine;

namespace Scripts.Navigation
{
    public class AreaLink : MonoBehaviour
    {
        [field: SerializeField] public Transform Start { get; private set; }
        [field: SerializeField] public Transform End { get; private set; }
    }
}
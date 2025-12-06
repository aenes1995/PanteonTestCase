using Scripts.Navigation;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineComponents_Luggage : WaitingLineComponents
    {
        [field: SerializeField] public AreaStatus AreaStatus_Part2 { get; private set; }
    }
}
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineComponents_Checkout : WaitingLineComponents
    {
        [field: SerializeField] public StackableContainer StackableContainer_Money;
        [field: SerializeField] public CustomerPlane CustomerPlane;
    }
}
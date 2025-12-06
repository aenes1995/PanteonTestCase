using System.Collections.Generic;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineComponents_Checkout : WaitingLineComponents
    {
        [field: SerializeField] public List<StackableContainer> StackableContainers_Money { get; private set; }
        [field: SerializeField] public CustomerPlane CustomerPlane { get; private set; }
    }
}
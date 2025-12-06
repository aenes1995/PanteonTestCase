using Scripts.InGameItem;
using UnityEngine;

namespace Scripts.Stackable
{
    public interface IStackableItem : IInGameItem
    {
        EStackableItemType StackableItemType { get; set; }
        float Size { get; set; }

        void EnableCollision();
        void DisableCollision();
        StackableContainer OwnerStackableContainer { get; set; }
    }
}
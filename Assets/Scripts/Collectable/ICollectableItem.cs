using Scripts.Collectable;
using Scripts.InGameItem;

namespace Collectable
{
    public interface ICollectableItem : IInGameItem
    {
        ECollectableItemType CollectableItemType { get; set; }
    }
}
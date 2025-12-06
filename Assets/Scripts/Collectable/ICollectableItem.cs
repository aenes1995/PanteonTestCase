using Scripts.InGameItem;

namespace Scripts.Collectable
{
    public interface ICollectableItem : IInGameItem
    {
        ECollectableItemType CollectableItemType { get; set; }
        
        bool IsCollected { get; set; }

        void Collect();
    }
}
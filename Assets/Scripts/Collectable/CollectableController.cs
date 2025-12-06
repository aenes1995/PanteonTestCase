using System.Collections.Generic;
using Scripts.ContextSystem;

namespace Scripts.Collectable
{
    public class CollectableController : ContextScript
    {
        private CollectableDetector _collectableDetector;

        private Dictionary<ECollectableItemType, CollectableHandlerBase> _collectableHandlers;
        
        public CollectableController(Dictionary<ECollectableItemType, CollectableHandlerBase> collectableHandlers, CollectableDetector collectableDetector)
        {
            _collectableHandlers = collectableHandlers;
            _collectableDetector = collectableDetector;
            
            _collectableDetector.OnDetected += OnDetected;
        }
        
        public override void Dispose()
        {
            _collectableDetector.OnDetected -= OnDetected;
        }

        private void OnDetected(ICollectableItem collectableItem)
        {
            if (collectableItem.CollectableItemType == ECollectableItemType.None)
                return;

            if (collectableItem.IsCollected)
                return;

            bool canGet = _collectableHandlers.TryGetValue(collectableItem.CollectableItemType, out var handler);

            if (!canGet)
                return;

            handler.Collect(collectableItem);
        }
    }
}
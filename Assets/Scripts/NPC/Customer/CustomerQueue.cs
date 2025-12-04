using System.Collections.Generic;

namespace Scripts.NPC.Customer
{
    public class CustomerQueue
    {
        private Queue<CustomerStateController> _queue = new();

        public int Count => _queue.Count;
        public int Capacity { get; private set; }

        public bool IsFull => Count >= Capacity;
        public bool IsEmpty => Count == 0;

        public CustomerQueue(int capacity)
        {
            Capacity = capacity;
        }

        public bool TryEnqueue(CustomerStateController customerStateController)
        {
            if (IsFull)
                return false;

            _queue.Enqueue(customerStateController);

            return true;
        }

        public bool TryDequeue(out CustomerStateController customerStateController)
        {
            customerStateController = default;
            
            if (IsEmpty)
                return false;

            customerStateController = _queue.Dequeue();
            
            return true;
        }
    }
}
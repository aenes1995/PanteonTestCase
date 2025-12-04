using System.Collections.Generic;

namespace Scripts.NPC.Customer
{
    public class CustomerStateController
    {
        private CustomerFSM _customerFSM { get; }

        private List<CustomerFSM.EState> _statesWithOrder = new()
        {
            CustomerFSM.EState.MoveTo_Stairs,
            CustomerFSM.EState.MoveTo_Plane
        };

        private int _currentIndex = 0;

        public CustomerStateController(CustomerFSM customerFSM)
        {
            _customerFSM = customerFSM;
        }
        
        public void Next()
        {
            if (_currentIndex >= _statesWithOrder.Count - 1)
                return;
            
            _currentIndex++;
            
            _customerFSM.SwitchState(_statesWithOrder[_currentIndex]);
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
    }
}
using System;
using Scripts.ContextSystem;
using Scripts.Player;

namespace Scripts.UI
{
    public class UIInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public MoneyDisplayWidget MoneyDisplayWidget;
        }
        
        public UIInstaller(GlobalParams globalParams)
        {
            Context.Container_Singleton.TryGetObject(out MoneyController moneyController);
            
            globalParams.MoneyDisplayWidget.Initialize(moneyController.CurrentValue);
        }
    }
}
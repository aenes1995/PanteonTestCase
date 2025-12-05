using System;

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
            globalParams.MoneyDisplayWidget.Initialize();
        }
    }
}
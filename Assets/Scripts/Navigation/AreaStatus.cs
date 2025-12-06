using UnityEngine;

namespace Scripts.Navigation
{
    public class AreaStatus : MonoBehaviour
    {
        public bool IsEnabled { get; private set; }

        public void Enable()
        {
            IsEnabled = true;
        }
    }
}
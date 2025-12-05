namespace Scripts.Core
{
    public interface IInitializableComponent
    {
        bool IsInitialized { get; set; }
        void Initialize();
    }
}
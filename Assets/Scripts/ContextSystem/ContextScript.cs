namespace Scripts.ContextSystem
{
    public abstract class ContextScript
    {
        protected static ContextManager _ContextManager;
        
        public bool IsEnabled { get; private set; }

        public ContextScript(bool isEnabled = false)
        {
            IsEnabled = false;
            _ContextManager.AddScript(this);

            if (isEnabled)
            {
                Enable();
            }
        }
        
        public static void Initialize(ContextManager context)
        {
            _ContextManager = context;
        }

        public void Enable()
        {
            IsEnabled = true;
            
            _ContextManager.Register(this);
        }

        public void Disable()
        {
            IsEnabled = false;
            
            _ContextManager.Unregister(this);
        }
        
        public virtual void Update()
        {
        }

        public virtual void FixedUpdate()
        {
        }

        public virtual void Dispose()
        {
        }
    }
}
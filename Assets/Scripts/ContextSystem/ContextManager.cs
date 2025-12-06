using System.Collections.Generic;
using Scripts.Core;
using UnityEngine;

namespace Scripts.ContextSystem
{
    public class ContextManager : MonoBehaviour
    {
        [SerializeField] private Context.GlobalParams _globalParams;

        private Context _context;
        
        private HashSet<ContextScript> _allExistedContextScripts = new();
        private HashSet<ContextScript> _currentContextScripts = new();
        private HashSet<ContextScript> _contextScriptsToAdd = new();
        private HashSet<ContextScript> _contextScriptsToRemove = new();
        
        private void Awake()
        {
            Construct();
        }

        private void OnDestroy()
        {
            DisposeAll();
            
            MessageBus.Clear();
        }

        private void Construct()
        {
            ContextScript.Initialize(this);

            _context = new Context(_globalParams);
            _context.InitializeContext();
        }

        private void Update()
        {
            foreach (var script in _contextScriptsToRemove)
            {
                _currentContextScripts.Remove(script);
            }
            
            _contextScriptsToRemove.Clear();

            foreach (var script in _contextScriptsToAdd)
            {
                _currentContextScripts.Add(script);
            }
            
            _contextScriptsToAdd.Clear();
            
            foreach (var script in _currentContextScripts)
            {
                script.Update();
            }
        }

        private void FixedUpdate()
        {
            foreach (var script in _currentContextScripts)
            {
                script.FixedUpdate();
            }
        }

        public void DisposeAll()
        {
            foreach (var existedContextScript in _allExistedContextScripts)
            {
                existedContextScript.Dispose();
            }
            
            _allExistedContextScripts.Clear();
        }

        public void AddScript(ContextScript contextScript)
        {
            _allExistedContextScripts.Add(contextScript);
        }

        public void Register(ContextScript contextScript)
        {
            _contextScriptsToAdd.Add(contextScript);
        }

        public void Unregister(ContextScript contextScript)
        {
            _contextScriptsToRemove.Remove(contextScript);
        }
    }
}
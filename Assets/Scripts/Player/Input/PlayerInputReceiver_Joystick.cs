using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.Player.Input
{
    public class PlayerInputReceiver_Joystick : IPlayerInputReceiver
    {
        private Joystick _joystick { get; }

        private Vector2 _inputVec = new Vector2();
        
        public PlayerInputReceiver_Joystick(Joystick joystick)
        {
            _joystick = joystick;
        }

        public Vector2 GetCurrentInput()
        {
            // prevents unnecessary garbage collections
            
            _inputVec.x = _joystick.Horizontal;
            _inputVec.y = _joystick.Vertical;
            
            return _inputVec;
        }
    }
}
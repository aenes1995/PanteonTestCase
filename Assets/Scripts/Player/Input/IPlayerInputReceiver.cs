using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.Player.Input
{
    public interface IPlayerInputReceiver
    {
        Vector2 GetCurrentInput();
    }
}
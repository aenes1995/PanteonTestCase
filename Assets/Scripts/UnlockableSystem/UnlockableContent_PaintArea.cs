using System;
using DG.Tweening;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public class UnlockableContent_PaintArea : UnlockableContentBase
    {
        [SerializeField] private GameObject _board;
        [SerializeField] private float _boardAppearDuration = 0.5f;
        
        protected override void OnProgressedHook(int resourceToAdd, Action<bool> onUnlockedCallback = null)
        {
        }

        protected override void OnUnlockedHook()
        {
            _board.SetActive(true);
            _board.transform.DOScale(Vector3.one, _boardAppearDuration).SetEase(Ease.OutBack);
            
            // do things here
        }
    }
}
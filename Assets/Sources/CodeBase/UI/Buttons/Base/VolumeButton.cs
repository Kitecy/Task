using System;
using UnityEngine;

namespace Task
{
    public abstract class VolumeButton : ActionButton
    {
        [SerializeField] protected VolumeController Controller;

        public event Action<bool> Clicked;

        protected void InvokeClickedEvent(bool value)
        {
            Clicked?.Invoke(value);
        }
    }
}

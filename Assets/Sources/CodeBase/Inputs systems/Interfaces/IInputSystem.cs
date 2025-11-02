using System;
using UnityEngine;

namespace Task
{
    public interface IInputSystem
    {
        event Action<Vector2> ClickedOnScreen;
        event Action<Vector2> Swiping;
    }
}

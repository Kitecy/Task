using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Task
{
    public class UniversalInputSystem : MonoBehaviour, IInputSystem
    {
        [SerializeField] private float _sensivity;
        [SerializeField] private float _minMagnitudeForSwipe = 1;

        [SerializeField] private bool _canClickThroughUI;

        public event Action<Vector2> ClickedOnScreen;
        public event Action<Vector2> Swiping;

        private Vector2 _startPos;
        private bool _isDragging;

        private void Update()
        {
            HandleMouseInput();
            HandleTouchInput();
        }

        private void HandleMouseInput()
        {
            if (!Input.mousePresent)
                return;

            if (EventSystem.current.IsPointerOverGameObject() && _canClickThroughUI == false)
                return;

            if (Input.GetMouseButtonDown(0))
            {
                _startPos = Input.mousePosition;
            }

            if (Input.GetMouseButton(0))
            {
                Vector2 deltaPosition = (Vector2)Input.mousePosition - _startPos;

                if (deltaPosition.sqrMagnitude > _minMagnitudeForSwipe)
                {
                    _isDragging = true;
                    Swiping?.Invoke(deltaPosition * _sensivity);
                    _startPos = Input.mousePosition;
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (_isDragging)
                {
                    _isDragging = false;
                    return;
                }

                ClickedOnScreen?.Invoke(Input.mousePosition);
            }
        }


        private void HandleTouchInput()
        {
            if (Input.touchCount == 0)
                return;

            if (EventSystem.current.IsPointerOverGameObject() && _canClickThroughUI == false)
                return;

            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                _startPos = touch.position;
                _isDragging = true;
            }

            if (touch.phase == TouchPhase.Moved && _isDragging)
            {
                Vector2 deltaPosition = touch.position - _startPos;
                Swiping?.Invoke(deltaPosition * _sensivity);
                _startPos = touch.position;
            }

            if (touch.phase == TouchPhase.Ended)
            {
                if (!_isDragging)
                {
                    return;
                }

                ClickedOnScreen?.Invoke(touch.position);
                _isDragging = false;
            }
        }
    }
}

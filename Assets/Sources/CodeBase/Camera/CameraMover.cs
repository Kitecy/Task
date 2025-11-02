using UnityEngine;

namespace Task
{
    public class CameraMover : MonoBehaviour
    {
        [SerializeField] private Vector2 _minborders;
        [SerializeField] private Vector2 _maxborders;
        [SerializeField] private UniversalInputSystem _universalInputSystem;
        [SerializeField] private bool _inverted;

        private Transform _transform;

        private void Start()
        {
            _transform = transform;
        }

        private void OnEnable()
        {
            _universalInputSystem.Swiping += OnSwiping;
        }

        private void OnDisable()
        {
            _universalInputSystem.Swiping -= OnSwiping;
        }

        private void OnSwiping(Vector2 deltaPosition)
        {
            Vector3 right = _inverted ? -_transform.right : _transform.right;
            Vector3 forward = _inverted ? -_transform.forward : _transform.forward;
            forward.y = 0;
            forward.Normalize();

            Vector3 delta = right * deltaPosition.x + forward * deltaPosition.y;

            _transform.position = new Vector3(
                Mathf.Clamp(_transform.position.x + delta.x, _minborders.x, _maxborders.x),
                _transform.position.y,
                Mathf.Clamp(_transform.position.z + delta.z, _minborders.y, _maxborders.y)
                );
        }
    }
}

using UnityEngine;
using UnityEngine.AI;

namespace Task
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private UniversalInputSystem _inputSystem;

        private Vector3 _moveTarget;

        private Manufacturer _targetManufacturer;

        public float CurrentSpeed => _agent.velocity.sqrMagnitude;

        private void Start()
        {
            _moveTarget = transform.position;
        }

        private void OnEnable()
        {
            _inputSystem.ClickedOnScreen += OnClicked;
        }

        private void Update()
        {
            if (_targetManufacturer != null &&
                !_agent.pathPending &&
                _agent.remainingDistance <= _agent.stoppingDistance)
            {
                _targetManufacturer.Claim();
                _targetManufacturer = null;
            }
        }

        private void OnDisable()
        {
            _inputSystem.ClickedOnScreen -= OnClicked;
        }

        private void OnClicked(Vector2 screenPoint)
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                _moveTarget = hit.point;
                _agent.SetDestination(_moveTarget);

                if (hit.collider.gameObject.TryGetComponent(out Manufacturer manufacturer))
                {
                    _targetManufacturer = manufacturer;
                    return;
                }

                _targetManufacturer = null;
            }
        }
    }
}

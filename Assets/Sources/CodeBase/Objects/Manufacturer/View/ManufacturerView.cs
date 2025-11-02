using TMPro;
using UnityEngine;

namespace Task
{
    public class ManufacturerView : MonoBehaviour
    {
        [SerializeField] private Manufacturer _manufacturer;
        [SerializeField] private TMP_Text _resourceName;
        [SerializeField] private TMP_Text _incomeText;

        private Transform _transform;

        private void Awake()
        {
            _transform = transform;

            OnIncomeChanged(_manufacturer.ResourceName, _manufacturer.Income);
        }

        private void OnEnable()
        {
            _manufacturer.IncomeChanged += OnIncomeChanged;
        }

        private void LateUpdate()
        {
            _transform.forward = Camera.main.transform.forward;
        }

        private void OnDisable()
        {
            _manufacturer.IncomeChanged -= OnIncomeChanged;
        }

        private void OnIncomeChanged(string resourceName, float income)
        {
            _resourceName.text = resourceName;
            _incomeText.text = income.ToString(Utility.Formatting);
        }
    }
}

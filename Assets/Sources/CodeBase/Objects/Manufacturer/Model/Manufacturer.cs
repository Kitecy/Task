using System;
using UnityEngine;

namespace Task
{
    public class Manufacturer : MonoBehaviour
    {
        [SerializeField] private Resource _resource;
        [SerializeField] private float _incomePerSecond;
        [SerializeField] private Storage _storage;

        private float _income;
        private float _timer;

        public event Action<string, float> IncomeChanged;

        public string ResourceName => _resource.VisibleName;
        public float Income => _income;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= Utility.Second)
            {
                AddIncome(_incomePerSecond);
                _timer = 0;
            }
        }

        public void Claim()
        {
            _storage.Add(_resource, _income);
            _income = 0;
            IncomeChanged?.Invoke(_resource.VisibleName, _income);
        }

        public void AddIncome(float income)
        {
            if (income < 0)
                throw new ArgumentNullException(nameof(income));

            _income += income;
            IncomeChanged?.Invoke(_resource.VisibleName, _income);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Task
{
    public class Storage : MonoBehaviour
    {
        [SerializeField] private List<Resource> _resourcesToEarn;

        private Dictionary<Resource, float> _counts = new();

        public IReadOnlyDictionary<Resource, float> CountsOfResources => _counts;

        private void Awake()
        {
            Load();
        }

        public void Add(Resource resource, float count)
        {
            if (resource == null)
                throw new ArgumentNullException(nameof(resource));

            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            if (_resourcesToEarn.Contains(resource) == false)
                throw new InvalidOperationException();

            _counts[resource] += count;

            Save();
        }

        private void Load()
        {
            foreach (Resource resource in _resourcesToEarn)
            {
                _counts.Add(resource, PlayerPrefs.GetFloat(resource.Id));
            }
        }

        private void Save()
        {
            foreach (Resource resource in _resourcesToEarn)
            {
                PlayerPrefs.SetFloat(resource.Id, _counts[resource]);
            }
        }
    }
}

using System;
using UnityEngine;

namespace Task
{
    [CreateAssetMenu(fileName = "Resource", menuName = "Task objects/Resource")]
    public class Resource : ScriptableObject
    {
        [SerializeField, HideInInspector] private string _id;
        [SerializeField, HideInInspector] private string _cachedName;

        [field: SerializeField] public string VisibleName { get; private set; }
        public string Id => _id;

        private void OnValidate()
        {
            if (_cachedName != name)
            {
                _cachedName = name;
                _id = Guid.NewGuid().ToString();
            }
        }
    }
}

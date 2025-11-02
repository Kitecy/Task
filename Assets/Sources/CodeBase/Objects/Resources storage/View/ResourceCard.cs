using TMPro;
using UnityEngine;

namespace Task
{
    public class ResourceCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _value;

        private Resource _resource;

        public Resource Resource => _resource;

        public void Initialize(Resource resource, float count)
        {
            _resource = resource ?? throw new System.ArgumentNullException(nameof(resource));
            _name.text = _resource.VisibleName;
            UpdateCount(count);
        }

        public void UpdateCount(float count)
        {
            _value.text = count.ToString(Utility.Formatting);
        }
    }
}

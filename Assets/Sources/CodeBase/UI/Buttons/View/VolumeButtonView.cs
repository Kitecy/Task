using TMPro;
using UnityEngine;

namespace Task
{
    public class VolumeButtonView : MonoBehaviour
    {
        [SerializeField] private VolumeButton _button;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private string _offText;
        [SerializeField] private string _onText;

        private void OnEnable()
        {
            _button.Clicked += OnClicked;
        }

        private void OnDisable()
        {
            _button.Clicked -= OnClicked;
        }

        private void OnClicked(bool isOn)
        {
            _text.text = isOn ? _onText : _offText;
        }
    }
}

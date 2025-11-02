using UnityEngine;
using UnityEngine.UI;

namespace Task
{
    [RequireComponent(typeof(Button), typeof(AudioSource))]
    public abstract class ActionButton : MonoBehaviour
    {
        private Button _button;
        private AudioSource _audioSource;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _audioSource = GetComponent<AudioSource>();
            _button.onClick.AddListener(Clicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        protected abstract void OnClick();

        private void Clicked()
        {
            OnClick();

            if (gameObject.activeInHierarchy == false)
            {
                GameObject tempOb = new GameObject("TempAudio");
                AudioSource source = tempOb.AddComponent<AudioSource>();
                source.outputAudioMixerGroup = _audioSource.outputAudioMixerGroup;
                source.clip = _audioSource.clip;

                source.Play();
                Destroy(tempOb, source.clip.length);

                return;
            }

            _audioSource.Play();
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Task
{
    public class VolumeController : MonoBehaviour
    {
        private const string MusicParameterName = "MusicVolume";
        private const string SoundsParameterName = "SoundsVolume";

        private readonly float _defaultValue = 1;
        private readonly float _minDecibel = -80;

        private readonly string _soundSaveKey = "Sound";
        private readonly string _musicSaveKey = "Music";

        [SerializeField] private AudioMixerGroup _mixer;

        public bool SoundEnabled { get; private set; }
        public bool MusicEnabled { get; private set; }

        private void Start()
        {
            SoundEnabled = PlayerPrefs.GetInt(_soundSaveKey, 1) == 1;
            MusicEnabled = PlayerPrefs.GetInt(_musicSaveKey, 1) == 1;

            if (SoundEnabled == false)
                SetOffSounds();

            if (MusicEnabled == false)
                SetOffMusic();
        }

        public void SetOnMusic()
        {
            _mixer.audioMixer.SetFloat(MusicParameterName, Mathf.Log10(_defaultValue) * 20);
            MusicEnabled = true;
            Save();
        }

        public void SetOffMusic()
        {
            _mixer.audioMixer.SetFloat(MusicParameterName, _minDecibel);
            MusicEnabled = false;
            Save();
        }

        public void SetOnSounds()
        {
            _mixer.audioMixer.SetFloat(SoundsParameterName, Mathf.Log10(_defaultValue) * 20);
            SoundEnabled = true;
            Save();
        }

        public void SetOffSounds()
        {
            _mixer.audioMixer.SetFloat(SoundsParameterName, _minDecibel);
            SoundEnabled = false;
            Save();
        }

        private void Save()
        {
            PlayerPrefs.SetInt(_soundSaveKey, Convert.ToInt32(SoundEnabled));
            PlayerPrefs.SetInt(_musicSaveKey, Convert.ToInt32(MusicEnabled));
        }
    }
}

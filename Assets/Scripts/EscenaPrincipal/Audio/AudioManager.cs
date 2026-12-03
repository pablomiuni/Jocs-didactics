using UnityEngine;
using UnityEngine.Audio;

namespace UnDiaAlBosc
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Mixer")]
        [SerializeField] private AudioMixer mainMixer;

        [Header("Fuentes de Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        private void Start()
        {
            // Cargar volúmenes guardados al iniciar el juego
            SetMasterVolume(PlayerPrefs.GetFloat("MasterVol", 0.8f));
            SetMusicVolume(PlayerPrefs.GetFloat("MusicVol", 0.8f));
            SetSFXVolume(PlayerPrefs.GetFloat("SFXVol", 0.8f));
        }

        // --- MÉTODOS DE REPRODUCCIÓN ---

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        // --- CONTROL DE VOLUMEN (SLIDERS) ---

        public void SetMasterVolume(float value) => SetMixerVolume("MasterVol", value);
        public void SetMusicVolume(float value) => SetMixerVolume("MusicVol", value);
        public void SetSFXVolume(float value) => SetMixerVolume("SFXVol", value);

        private void SetMixerVolume(string parameterName, float sliderValue)
        {
            // Los Sliders van de 0.0001 a 1, pero el AudioMixer trabaja en decibelios (-80dB a 0dB)
            float db = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
            mainMixer.SetFloat(parameterName, db);
            PlayerPrefs.SetFloat(parameterName, sliderValue);
        }
    }
}

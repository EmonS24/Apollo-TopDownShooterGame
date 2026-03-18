using UnityEngine;

namespace TopDown.Audio
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        public AudioClip buttonClick;

        private void Start()
        {
            float musicVolume = PlayerPrefs.GetFloat("musicVolume", 1f);
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

            SetMusicVolume(musicVolume);
            SetSfxVolume(sfxVolume);
        }

        public void PlaySfx(AudioClip clip)
        {
            sfxSource.PlayOneShot(clip);
        }

        public void SetMusicVolume(float volume)
        {
            musicSource.volume = volume;
        }

        public void SetSfxVolume(float volume)
        {
            sfxSource.volume = volume;
        }

        public void PlayMusic(AudioClip newClip, bool loop = true)
        {
            if (musicSource.clip == newClip) return;

            musicSource.clip = newClip;
            musicSource.loop = loop;
            musicSource.Play();
        }
    }
}

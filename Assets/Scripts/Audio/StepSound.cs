using UnityEngine;

namespace TopDown.Audio
{
    public class StepSound : MonoBehaviour
    {
        [SerializeField] private AudioClip[] stepSounds;
        private SoundManager soundManager;

        private void Awake()
        {
            if (soundManager == null)
            {
                GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
                if (audioObj != null)
                {
                    soundManager = audioObj.GetComponent<SoundManager>();
                }
            }
        }

        public void PlayStepSound()
        {
            if (stepSounds == null || stepSounds.Length == 0) return;

            int randomStepSoundIndex = Random.Range(0, stepSounds.Length);
            soundManager?.PlaySfx(stepSounds[randomStepSoundIndex]);
        }
    }
}

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static Unity.VisualScripting.Member;

public class Audio: MonoBehaviour
{

    public void PlaySounds( AudioSource audioSource)
    {
        if ( audioSource != null)
        {
            StopSounds(audioSource);
            audioSource.time = 0f;
            audioSource.Play();
        }
    }
    public void StopSounds(AudioSource audioSource)
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    public void PauseSounds(AudioSource audioSource)
    {
        if (audioSource != null)
        {
            audioSource.Pause();
        }
    }

}

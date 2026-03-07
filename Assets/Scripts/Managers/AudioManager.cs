using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource oneShotSource;
    public AudioSource ambientSource;

    public static AudioManager Instance;

    public void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
    }
    public void PlayOneShotAudioClip(AudioClip clip)
    {
        oneShotSource.clip = clip;
        oneShotSource.Play();

    }

    public void StopSounds()
    {
        oneShotSource.Stop();
    }

}
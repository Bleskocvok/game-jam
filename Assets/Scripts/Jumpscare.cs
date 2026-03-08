using UnityEngine;

public class Jumpscare : MonoBehaviour
{
    public AudioClip evilSound;

    void Start()
    {
        AudioManager.Instance.PlayOneShotAudioClip(evilSound);
    }

}

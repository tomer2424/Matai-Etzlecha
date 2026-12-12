using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    private AudioSource audioSource;

    // The same clip can't play again before this many seconds passed
    [SerializeField] private float minTimeBetweenSameSound = 0.05f;
    private Dictionary<AudioClip, float> lastTimePlayed = new Dictionary<AudioClip, float>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip)
    {
        // unscaledTime keeps running when Time.timeScale is 0 (cards screen, pause)
        float now = Time.unscaledTime;

        if ( (lastTimePlayed.TryGetValue(clip, out float lastTime)) && (now - lastTime < minTimeBetweenSameSound) )
        {
            return;
        }

        audioSource.PlayOneShot(clip);
        lastTimePlayed[clip] = now;
    }
}

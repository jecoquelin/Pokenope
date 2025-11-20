using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MultipleSoundPlayer : MonoBehaviour
{
    private AudioSource _audioSource;

    public AudioClip[] soundClips;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(int index)
    {
        if (index < 0 || index >= soundClips.Length) return;
        _audioSource.PlayOneShot(soundClips[index]);
    }
}

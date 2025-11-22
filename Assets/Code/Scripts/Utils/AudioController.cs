using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SoundGroup
{
    public string groupName;
    public AudioClip[] clips;
}

[RequireComponent(typeof(AudioSource))]
public class AudioController : MonoBehaviour
{
    [Header("Sound Groups")]
    [SerializeField] private SoundGroup[] soundGroups;

    private AudioSource _audioSource;
    private Dictionary<string, AudioClip[]> _soundDictionary;
    
    // Stores the timestamp when a specific group will finish playing
    private Dictionary<string, float> _groupCooldowns;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _soundDictionary = new Dictionary<string, AudioClip[]>();
        _groupCooldowns = new Dictionary<string, float>();

        foreach (SoundGroup group in soundGroups)
        {
            if (_soundDictionary.ContainsKey(group.groupName)) continue; 
            _soundDictionary.Add(group.groupName, group.clips);
        }
    }

    /// <summary>
    /// Plays a random sound from the requested group.
    /// </summary>
    /// <param name="groupName"></param>
    /// <param name="preventOverlap">If true, the sound won't play if this specific group is already playing.</param>
    public float PlaySound(string groupName, bool preventOverlap = false)
    {
        if (!_soundDictionary.TryGetValue(groupName, out var clips)) return 0f;
        if (clips == null || clips.Length == 0) return 0f;

        // Check if the group is currently blocked by a cooldown
        if (preventOverlap)
        {
            if (_groupCooldowns.TryGetValue(groupName, out float endTime))
            {
                if (Time.time < endTime) return 0f; // Still playing, skip
            }
        }

        var clipToPlay = clips[Random.Range(0, clips.Length)];

        if (clipToPlay)
        {
            _audioSource.PlayOneShot(clipToPlay);
            
            // Update the cooldown for this group if overlap prevention is requested
            if (preventOverlap)
            {
                _groupCooldowns[groupName] = Time.time + clipToPlay.length;
            }
            
            return clipToPlay.length;
        }
        
        return 0f;
    }
}
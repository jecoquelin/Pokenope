using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Une classe "helper" qui permet de voir nos groupes de sons
/// dans l'Inspecteur d'Unity.
/// </summary>
[System.Serializable]
public class SoundGroup
{
    public string groupName;
    public AudioClip[] clips;
}

/// <summary>
/// Un contrôleur audio générique qui peut jouer des sons
/// au hasard à partir de groupes de sons définis par un nom.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioController : MonoBehaviour
{
    [Header("Groupes de Sons")]
    [Tooltip("Définissez tous les groupes de sons pour cet objet ici.")]
    [SerializeField] private SoundGroup[] soundGroups;

    private AudioSource _audioSource;
    
    private Dictionary<string, AudioClip[]> _soundDictionary;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        
        _soundDictionary = new Dictionary<string, AudioClip[]>();

        foreach (SoundGroup group in soundGroups)
        {
            if (_soundDictionary.ContainsKey(group.groupName)) continue; 
            _soundDictionary.Add(group.groupName, group.clips);
        }
    }

    /// <summary>
    /// Fonction publique principale. Joue un son au hasard du groupe demandé.
    /// C'est cette fonction que vos autres scripts et vos Animation Events appelleront.
    /// </summary>
    /// <param name="groupName">Le nom du groupe de sons à jouer (ex: "Attack", "Footstep")</param>
    public float PlaySound(string groupName)
    {
        if (!_soundDictionary.TryGetValue(groupName, out var clips)) return 0;
        if (clips == null || clips.Length == 0) return 0;

        var clipToPlay = clips[Random.Range(0, clips.Length)];

        if (clipToPlay)
            _audioSource.PlayOneShot(clipToPlay);
        
        return clipToPlay.length;
    }
}
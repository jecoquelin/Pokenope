using System;
using UnityEngine;


public class SprayAttack : MonoBehaviour
{
    [Tooltip("Damages per second")]
    [SerializeField] private float damage = 0.001f;
    [Tooltip("In seconds")]
    [SerializeField] private float duration = 5f;
    [SerializeField] private float fadeOutTime = 0.5f; 

    [SerializeField] private GameObject root;
    
    private AudioSource _audioSource;
    private float _startParticlesRate;
    private float _startAudioVolume;
    private float _currentLifetime;
    private float _fadeOutStartTime;
    
    private Entity _owner;
    
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        
        _startAudioVolume = 1f;
        
        _audioSource.volume = _startAudioVolume;
        _audioSource.Play();
        
        _fadeOutStartTime = duration - fadeOutTime;

        Destroy(root, duration);
    }

    void Update()
    {
        _currentLifetime += Time.deltaTime;

        if (!(_currentLifetime >= _fadeOutStartTime)) return;
        
        var fadeProgress = Mathf.Clamp01((_currentLifetime - _fadeOutStartTime) / fadeOutTime);
        var remainingMultiplier = 1.0f - fadeProgress;
        
        _audioSource.volume = _startAudioVolume * remainingMultiplier;
    }
    
    public void SetOwner(Entity owner)
    {
        _owner = owner;
    }

    private void OnParticleCollision(GameObject other)
    {
        var entity = other.GetComponent<Entity>();

        if (!entity) return;
        if (entity == _owner) return;
        entity.TakeDamage(damage, _owner);
    }
}

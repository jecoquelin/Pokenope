using System.Collections;
using UnityEngine;

public class PokeballProjectile : Projectile
{
    const float HealthPercentCapture = 0.2f; // 20% health or less guarantees capture
    
    [Header("Capture Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float minCaptureChance = 0.001f; // 0.1% de chance à 100% de vie
    [Range(0f, 1f)]
    [SerializeField] private float maxCaptureChance = 1.0f; // 100% de chance à 0% de vie
    [SerializeField] private AudioController audioController;
    
    private GameObject _body;
    protected Animation Animations;
    
    protected AnimationClip OpeningClip;
    protected AnimationClip CaptureClip;

    protected bool IsCapturing = false;
    
    public void Start()
    {
        _body = transform.Find("Pokeball").gameObject;
        Animations = _body.GetComponent<Animation>();
        
        OpeningClip = Animations.GetClip("PokeballOpening");
        CaptureClip = Animations.GetClip("PokeballCapturing");
    }
    
    protected override void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Entity"))
            PlayCollisionSound();
        
        OnOverlap(other.gameObject);
    }
    
    protected override void OnOverlap(GameObject other)
    {
        if (IsCapturing) return;
        
        var entity = other.GetComponent<Entity>();
        if (entity == null) return;
        
        if (entity == Owner) return;
        
        IsCapturing = true;
        
        if (!IsCaptureSuccessful(entity))
        {
            // Make the pokeball bounce off the entity
            var bounce = (transform.position - entity.transform.position).normalized;
            SetDirection(bounce);
            audioController.PlaySound("miss");

            // On utilise la variable au lieu d'une valeur fixe
            Rb.AddForce(bounce * Random.Range(.6f, 1f) * 5f, ForceMode.Impulse);
            Destroy(gameObject, 0.5f);
            return;
        }
        
        var direction = (entity.transform.position - transform.position).normalized;
        SetDirection(direction);
        
        Rb.linearVelocity = Vector3.zero;
        Rb.angularVelocity = Vector3.zero;
        Rb.useGravity = false;
        Rb.isKinematic = true;

        StartCoroutine(entity.CompareTag("Player")
            ? CapturePlayerSequenceCoroutine(entity)
            : CaptureSequenceCoroutine(entity));
    }
    
    private bool IsCaptureSuccessful(Entity entity)
    {
        var healthPercent = entity.Health / entity.MaxHealth;
        var captureProgress = 1.0f - healthPercent;
        var captureCurve = Mathf.Pow(captureProgress, 2);
        var captureChance = Mathf.Lerp(minCaptureChance, maxCaptureChance, captureCurve);
        
        var probability = Random.Range(0f, 1f);
        return probability < captureChance;
    }
    
    private IEnumerator CaptureSequenceCoroutine(Entity entityToCapture)
    {
        Animations.Play(OpeningClip.name);
        
        yield return new WaitForSeconds(OpeningClip.length / 2);
        
        Destroy(entityToCapture.gameObject);
        
        yield return new WaitForSeconds(OpeningClip.length / 2);
        
        Rb.useGravity = true;
        Rb.isKinematic = false;
        
        // Wait until the pokeball touch the ground
        while (Rb.linearVelocity.y > 0.01f) yield return null;
        
        Animations.Play(CaptureClip.name);
        
        yield return new WaitForSeconds(CaptureClip.length);
        Destroy(gameObject);
    }
    
    private IEnumerator CapturePlayerSequenceCoroutine(Entity entityToCapture)
    {
        Animations.Play(OpeningClip.name);
        
        if (entityToCapture.CompareTag("Player"))
        {
            yield return new WaitForSeconds(OpeningClip.length * .8f);
            
            var player = entityToCapture.GetComponent<PlayerEntity>();
            player.OnCapturedByPokeball();
            Destroy(gameObject);
        }
        else
        {
            yield return new WaitForSeconds(OpeningClip.length / 2);
            
            Destroy(entityToCapture.gameObject);
            
            yield return new WaitForSeconds(OpeningClip.length / 2);
        
            Rb.useGravity = true;
            Rb.isKinematic = false;
        
            // Wait until the pokeball touch the ground
            while (Rb.linearVelocity.y > 0.01f) yield return null;
        
            Animations.Play(CaptureClip.name);
        
            yield return new WaitForSeconds(CaptureClip.length);
            Destroy(gameObject);
        }
    }
}

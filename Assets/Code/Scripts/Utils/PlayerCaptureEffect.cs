using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerCaptureEffect : MonoBehaviour
{
    [Header("Configuration VR")]
    [Tooltip("Le transform racine du joueur (XR Origin ou CameraRig)")]
    [SerializeField] private Transform playerRig;
    [Tooltip("La caméra principale (pour les effets visuels)")]
    [SerializeField] private Camera playerCamera;

    [Header("Paramètres d'Animation")]
    [SerializeField] private float animationDuration = 1.2f;
    [SerializeField] private AnimationCurve suctionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Effets Visuels (Post-Process)")]
    [Tooltip("Le Volume URP pour contrôler la vignette ou la distorsion")]
    [SerializeField] private Volume postProcessVolume;
    
    private bool _isBeingCaptured = false;

    private Vignette _vignette;

    private void Start()
    {
        if (postProcessVolume == null || !postProcessVolume.profile.TryGet(out Vignette v)) return;
        
        _vignette = v;
        _vignette.intensity.value = 0f;
    }

    public void TriggerCapture(Transform pokeballCenter)
    {
        if (_isBeingCaptured) return;
        
        StartCoroutine(CaptureRoutine(pokeballCenter));
    }

    private IEnumerator CaptureRoutine(Transform target)
    {
        _isBeingCaptured = true;

        var startCameraPos = playerCamera.transform.position;
        var startScale = playerRig.localScale;

        var elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            var t = elapsedTime / animationDuration;
            var curveValue = suctionCurve.Evaluate(t);

            var desiredCameraPos = Vector3.Lerp(startCameraPos, target.position, curveValue);
            
            var currentOffset = playerCamera.transform.position - playerRig.position;
            playerRig.position = desiredCameraPos - currentOffset;

            playerRig.localScale = Vector3.Lerp(startScale, Vector3.one * 0.05f, curveValue);

            _vignette.intensity.value = Mathf.Lerp(0f, 1f, curveValue);

            yield return null;
        }

        playerRig.localScale = Vector3.one;
    }
}
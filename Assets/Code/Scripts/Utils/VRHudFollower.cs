using UnityEngine;

public class VRHudFollower : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _distance = 2.0f;
    [SerializeField] private float _smoothSpeed = 5.0f;
    
    // If true, the HUD stays level with the horizon (prevents tilting up/down too much)
    [SerializeField] private bool _lockXRotation = false; 

    private void Start()
    {
        // Auto-find main camera if not assigned, for generic usage
        if (_cameraTransform == null && Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (!_cameraTransform) return;

        // 1. Calculate target position in front of the camera
        // We project the forward vector on the horizontal plane if we want a more stable UI
        Vector3 forwardDirection = _cameraTransform.forward;
        if (_lockXRotation)
        {
            forwardDirection.y = 0;
            forwardDirection.Normalize();
        }

        Vector3 targetPosition = _cameraTransform.position + (forwardDirection * _distance);

        // 2. Smoothly interpolate position (Damping)
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * _smoothSpeed);

        // 3. Make the UI face the user
        // We use LookAt but reverse the forward vector so the UI text isn't mirrored 
        // (Canvas/Quads often look 'backwards' if you just LookAt the camera directly)
        transform.LookAt(transform.position + _cameraTransform.rotation * Vector3.forward, _cameraTransform.rotation * Vector3.up);
    }
}
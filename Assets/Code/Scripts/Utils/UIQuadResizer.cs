using UnityEngine;

[ExecuteAlways]
public class UIQuadResizer : MonoBehaviour
{
    [SerializeField] private RenderTexture _targetTexture;
    [SerializeField] private float _heightInMeters = 1.0f;

    private void Update()
    {
        if (!_targetTexture) return;

        float ratio = (float)_targetTexture.width / _targetTexture.height;
        
        // Apply scale: X = width (based on ratio), Y = height (fixed), Z = 1
        transform.localScale = new Vector3(_heightInMeters * ratio, _heightInMeters, 1f);
    }
}
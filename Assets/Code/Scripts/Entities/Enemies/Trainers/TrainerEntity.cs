using System;
using TMPro;
using UnityEngine;

public class TrainerEntity : EnemyEntity
{
    [SerializeField] private GameObject lifeText;
    private TextMeshProUGUI _lifeTextMesh;
    
    private void Start()
    {
        _lifeTextMesh = lifeText.GetComponent<TextMeshProUGUI>();
    }
    
    private void Update()
    {
        _lifeTextMesh.text = health.ToString("F1");
    }
}

using System;
using UnityEngine;


public class Footstep : MonoBehaviour
{
    private MultipleSoundPlayer _soundPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _soundPlayer = GetComponent<MultipleSoundPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        _soundPlayer.PlaySound(0);
    }
}

using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private InputEntry[] inputEntries;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var entry in inputEntries)
        {
            entry.action.action.performed += ctx => entry.onAction.Invoke();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

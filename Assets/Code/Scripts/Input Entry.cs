using UnityEngine.Events;
using UnityEngine.InputSystem;

[System.Serializable]
public class InputEntry
{
    public InputActionReference action;
    public UnityEvent onAction;
}

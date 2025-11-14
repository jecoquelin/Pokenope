using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public virtual void Interact(Entity entity)
    {
        Debug.Log($"{entity.name} interacted with {name}");
    }

    public virtual void OnEnterArea(Entity entity)
    {
        Debug.Log($"{entity.name} entered in {name}");
    }

    public virtual void OnExitArea(Entity entity)
    {
        Debug.Log($"{entity.name} exited in {name}");
    }
}

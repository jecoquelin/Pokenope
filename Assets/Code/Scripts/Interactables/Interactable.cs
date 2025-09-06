using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public virtual void Interact(Entity entity)
    {
        Debug.Log($"{entity.name} interacted with {name}");
    }
}

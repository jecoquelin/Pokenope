using UnityEngine;

public class InteractableExample : Interactable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Interact(Entity entity)
    {
        entity.TakeDamage(10);
    }
}

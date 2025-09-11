using System;
using UnityEngine;
[RequireComponent(typeof(FollowPlayerAround))]
public class Bush : Interactable
{
    private FollowPlayerAround followScript;

    [Header("L'object qui contient les baies")]
    public GameObject berries;

    private bool canEat = true;

    void Start()
    {
        followScript = gameObject.GetComponent<FollowPlayerAround>();
    }

    public override void Interact(Entity entity)
    {
        if (!canEat) return;
        
        followScript.enabled = false;
        followScript.objectToShow.SetActive(false);

        berries.SetActive(false);

        entity.Heal(3);
        Debug.Log("Le joueur a mangé les baies ! " + entity.Health);
        canEat = false;
    }
}

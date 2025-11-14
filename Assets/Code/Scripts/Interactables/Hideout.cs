using System;
using UnityEngine;
[RequireComponent(typeof(FollowPlayerAround))]
public class Hideout : Interactable
{
    private FollowPlayerAround followScript;

    void Start()
    {
        followScript = gameObject.GetComponent<FollowPlayerAround>();
    }

    public override void Interact(Entity entity)
    {
        if (entity is not PlayerEntity player) return;

        if (player.Hidden)
        {
            Debug.Log("Le joueur sort de la cachette");
            player.Hidden = false;
            followScript.height = 0.5f;
            player.SetPosition(new Vector3(transform.position.x, transform.position.y, transform.position.z));
        }
        else
        {
            Debug.Log("Le joueur entre dans la cachette");
            player.Hidden = true;
            followScript.height = 0.1f;
            player.SetPosition(new Vector3(transform.position.x, -1.2f, transform.position.z));
        }
    }
}

using System;
using UnityEngine;
[RequireComponent(typeof(FollowPlayerAround))]
public class Bush : Interactable
{
    private FollowPlayerAround followScript;
    private TutorialManager tutorialManager;


    [Header("L'object qui contient les baies")]
    public GameObject berries;

    private bool canEat = true;

    void Start()
    {
        followScript = gameObject.GetComponent<FollowPlayerAround>();
        tutorialManager = FindAnyObjectByType<TutorialManager>();
    }

    public override void Interact(Entity entity)
    {
        if (!canEat) return;
        
        followScript.enabled = false;
        followScript.objectToShow.SetActive(false);

        berries.SetActive(false);

        entity.Heal(50);
        Debug.Log("Le joueur a mangé les baies ! " + entity.Health);
        canEat = false;
        
        tutorialManager?.OnBerryEaten();

    }
}

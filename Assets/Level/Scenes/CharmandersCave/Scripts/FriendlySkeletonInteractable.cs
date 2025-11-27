using UnityEngine;

public class FriendlySkeleton : Interactable
{
    private DialogueSystem dialogueSystem;
    private Animator animator;

    private void Start()
    {
        dialogueSystem = GetComponent<DialogueSystem>();
        animator = GetComponent<Animator>();
    }

    public override void Interact(Entity entity)
    {
        base.Interact(entity);
        Debug.Log("Coucou");
        // Démarrer le dialogue
        if (dialogueSystem != null)
        {
            dialogueSystem.StartDialogue();
            Debug.Log("ALLEZ PARLE");
        }

        // Jouer l'animation de discussion si elle existe
        if (animator != null)
        {
            animator.SetTrigger("StartTalk");
        }
    }
}
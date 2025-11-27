using UnityEngine;

public class NPCInteractable : Interactable
{
    private DialogueSystem dialogueSystem;
    private Animator animator;

    private void Start()
    {
        dialogueSystem = GetComponent<DialogueSystem>();
        animator = GetComponent<Animator>();
    }

    public override void Interact(Entity entity)  // Notez le "override" et le type "Entity"
    {
        base.Interact(entity);
        Debug.Log("Interaction avec le NPC");
        
        if (dialogueSystem != null)
        {
            Debug.Log("Démarrage du dialogue");
            dialogueSystem.StartDialogue();
        }
        else
        {
            Debug.LogWarning("DialogueSystem est null sur " + gameObject.name);
        }

        if (animator != null)
        {
            animator.SetTrigger("StartTalk");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Collision détectée avec {other.gameObject.name}");
        Debug.Log($"Tag de l'objet : {other.tag}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Joueur à portée - Appuyez sur F pour interagir");
            other.GetComponent<PlayerEntity>()?.SetCurrentInteractable(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerEntity>()?.SetCurrentInteractable(null);
        }
    }
}
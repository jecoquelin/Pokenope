using UnityEngine;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public string text;
        [Tooltip("Animation à jouer pendant cette ligne (optionnel)")]
        public string animationTrigger;
    }

    [SerializeField] private DialogueLine[] dialogueLines;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private float textDisplayDelay = 0.05f;
    
    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private NPCController npcController;

    // Vos variables existantes...
    
    [Header("Follow Settings")]
    [SerializeField] private float followDistance = 2f; // Distance à maintenir avec le joueur
    [SerializeField] private float moveSpeed = 3f; // Vitesse de déplacement
    [SerializeField] private float rotationSpeed = 5f; // Vitesse de rotation
    
    private Transform playerTransform; // Référence au transform du joueur
    private CharacterController characterController; // Si vous utilisez un CharacterController
    private bool shouldFollow = false;

    private void Start()
    {
        // Votre code existant...
        npcController = GetComponent<NPCController>();
        dialoguePanel.SetActive(false);
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Votre code existant pour la bulle de dialogue...

        if (isDialogueActive && shouldFollow)
        {
            FollowPlayer();
        }
    }

    private void FollowPlayer()
    {
        if (playerTransform == null) return;

        // Calculer la direction vers le joueur
        Vector3 directionToPlayer = playerTransform.position - transform.position;
        directionToPlayer.y = 0; // Ignorer la différence de hauteur
        float distanceToPlayer = directionToPlayer.magnitude;

        // Rotation vers le joueur
        if (directionToPlayer != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Déplacement seulement si on est trop loin
        if (distanceToPlayer > followDistance)
        {
            Vector3 movement = directionToPlayer.normalized * moveSpeed * Time.deltaTime;
            
            // Si vous utilisez un CharacterController
            if (characterController != null)
            {
                characterController.SimpleMove(movement);
            }
            // Sinon, utilisez le Transform directement
            else
            {
                transform.position += movement;
            }
        }
    }

    public void StartDialogue()
    {
        if (!isDialogueActive)
        {
            isDialogueActive = true;
            currentLineIndex = 0;
            dialoguePanel.SetActive(true);
            shouldFollow = true; // Activer le suivi
            DisplayNextLine();
        }
        else
        {
            DisplayNextLine();
        }
    }

    private void DisplayNextLine()
    {
        if (currentLineIndex < dialogueLines.Length)
        {
            dialogueText.text = dialogueLines[currentLineIndex].text;
        
            // Déclenche l'animation de talk
            npcController.PlayTalkAnimation();
                
            currentLineIndex++;
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);
        currentLineIndex = 0;
        shouldFollow = false; // Désactiver le suivi
    }
}
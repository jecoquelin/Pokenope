using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour, ITutorialObserver
{
    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TextMeshProUGUI instructionText;

    [Header("Player References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerEntity playerEntity;

    [Header("Tutorial Settings")]
    [SerializeField] private float minMovementDistance = 1f;
    [SerializeField] private float minRotationAngle = 30f;
    [SerializeField] private float checkInterval = 0.5f;
    [SerializeField] private float successDelay = 1.5f;

    [Header("Tutorial Steps")]
    [SerializeField] private string[] tutorialInstructions = {
        "Bienvenue dans le tutoriel !\nUtilisez le stick analogique gauche ou les touches ZQSD pour vous déplacer vers la gauche",
        "Déplacez-vous vers la droite",
        "Avancez droit devant vous",
        "Tournez-vous (stick droit ou souris)",
        "Lancez votre attaque de base (gâchette droite ou clic gauche)",
        "Lancez votre attaque secondaire (gâchette gauche ou touche E)",
        "Lancez votre attaque spéciale (deux gâchettes ou touche R)",
        "Approchez-vous d'un buisson avec des baies et appuyez sur F pour les manger"
    };


    private int currentStep = 0;
    private bool[] stepCompleted;
    private Vector3 lastPosition;
    private float lastRotationY;
    private float checkTimer;
    private float successTimer;
    private bool tutorialActive = true;
    private bool waitingForNextStep = false;

    private void Start()
    {
        stepCompleted = new bool[tutorialInstructions.Length];
        lastPosition = playerTransform.position;
        lastRotationY = playerTransform.eulerAngles.y;
        
        PlayerPrefs.DeleteKey("TutorialCompleted");

        if (PlayerPrefs.GetInt("TutorialCompleted", 0) == 1)
        {
            tutorialActive = false;
            tutorialPanel.SetActive(false);
            return;
        }

        if (playerEntity != null)
        {
            playerEntity.RegisterTutorialObserver(this);
        }

        StartTutorial();
    }

    private void OnDestroy()
    {
        if (playerEntity != null)
        {
            playerEntity.UnregisterTutorialObserver(this);
        }
    }

    private void StartTutorial()
    {
        tutorialPanel.SetActive(true);
        ShowCurrentStep();
    }

    private void Update()
    {
        if (!tutorialActive || currentStep >= tutorialInstructions.Length) return;

        if (waitingForNextStep)
        {
            successTimer -= Time.deltaTime;
            if (successTimer <= 0)
            {
                waitingForNextStep = false;
                NextStep();
            }
            return;
        }

        checkTimer += Time.deltaTime;
        if (checkTimer < checkInterval) return;
        checkTimer = 0f;

        Vector3 currentPosition = playerTransform.position;
        float currentRotationY = playerTransform.eulerAngles.y;
        Vector3 movement = currentPosition - lastPosition;

        switch (currentStep)
        {
            case 0: // Déplacement gauche
                if (movement.x < -minMovementDistance)
                {
                    CompleteStep();
                }
                break;

            case 1: // Déplacement droite
                if (movement.x > minMovementDistance)
                {
                    CompleteStep();
                }
                break;

            case 2: // Déplacement avant
                if (movement.z > minMovementDistance)
                {
                    CompleteStep();
                }
                break;

            case 3: // Rotation
                float rotationDifference = Mathf.Abs(Mathf.DeltaAngle(lastRotationY, currentRotationY));
                if (rotationDifference > minRotationAngle)
                {
                    CompleteStep();
                }
                break;

            case 4: // Attaque de base
                // La vérification se fait via OnAttackExecuted
                break;

            case 5: // Attaque secondaire
                // La vérification se fait via OnAttackExecuted
                break;

            case 6: // Attaque spéciale
                // La vérification se fait via OnAttackExecuted
                break;
            
            case 7: // Manger une baie
                // Géré par OnBerryEaten
                break;
        }

        lastPosition = currentPosition;
        lastRotationY = currentRotationY;
    }

    public void OnAttackExecuted(int attackIndex)
    {
        if (!tutorialActive || currentStep < 4 || currentStep > 6) return;

        if (attackIndex == currentStep - 4) // 0,1,2 correspondent aux étapes 4,5,6
        {
            CompleteStep();
        }
    }
    
    public void OnBerryEaten()
    {
        if (!tutorialActive || currentStep != 7) return;
        CompleteStep();
    }


    private void CompleteStep()
    {
        if (stepCompleted[currentStep]) return;

        stepCompleted[currentStep] = true;
        instructionText.text = "Bravo, vous avez réussi !";
        waitingForNextStep = true;
        successTimer = successDelay;
    }

    private void NextStep()
    {
        currentStep++;
        if (currentStep < tutorialInstructions.Length)
        {
            ShowCurrentStep();
            lastPosition = playerTransform.position;
            lastRotationY = playerTransform.eulerAngles.y;
        }
        else
        {
            CompleteTutorial();
        }
    }

    private void ShowCurrentStep()
    {
        instructionText.text = tutorialInstructions[currentStep];
    }

    private void CompleteTutorial()
    {
        tutorialActive = false;
        tutorialPanel.SetActive(false);
        PlayerPrefs.SetInt("TutorialCompleted", 1);
        PlayerPrefs.Save();
    }

    public void ResetTutorial()
    {
        PlayerPrefs.DeleteKey("TutorialCompleted");
        tutorialActive = true;
        currentStep = 0;
        stepCompleted = new bool[tutorialInstructions.Length];
        StartTutorial();
    }
}
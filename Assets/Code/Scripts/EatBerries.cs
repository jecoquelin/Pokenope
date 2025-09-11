using UnityEngine;
using UnityEngine.InputSystem;

public class EatBerries : MonoBehaviour
{

    // c'est de la merde il manque la classe interactable

    [Header("L'object qui contient les baies")]
    public GameObject berries;

    private FollowPlayerAround followScript;

    private bool canEat = false;
    private InputAction interaction;

    void Start()
    {
        followScript = gameObject.GetComponent<FollowPlayerAround>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canEat = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canEat = false;
        }
    }

    void OnEnable()
    {
        interaction.Enable();
        // inputActions.Player.Interact.performed += OnInteract; // on écoute l’action
    }

    void OnDisable()
    {
        // interaction.Player.Interact.performed -= OnInteract;
        interaction.Disable();
    }

    public void EatBerriesAction(InputAction.CallbackContext context)
    {
        if (!canEat) return;

        berries.SetActive(false);

        if (followScript)
        {
            followScript.enabled = false;
            followScript.objectToShow.SetActive(false);
        }

        // TODO : soigner le joueur de 3 points de vie
        Debug.Log("Le joueur a mangé les baies !");
    }

    // private void OnInteract(InputAction.CallbackContext context)
    // {
    //     if (!canEat) return;

    //     berries.SetActive(false);

    //     if (followScript)
    //     {
    //         followScript.enabled = false;
    //         followScript.objectToShow.SetActive(false);
    //     }

    //     // TODO : soigner le joueur de 3 points de vie
    //     Debug.Log("Le joueur a mangé les baies !");
    // }
}

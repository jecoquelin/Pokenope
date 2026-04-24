using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportZone : MonoBehaviour
{
    [SerializeField] private string targetSceneName; // Nom de la scène de destination
    [SerializeField] private Transform leftController;

    private void OnTriggerEnter(Collider other)
    {
        // Vérifie si c'est le joueur qui entre dans la zone
        if (other.CompareTag("Player"))
        {
            bool isLifeRockInHand = IsLifeRockInLeftHand();

            if (targetSceneName == "FinalScene" && !isLifeRockInHand)
            {
                Debug.Log("LifeRock is NOT in hand → Cannot teleport.");
                return; // Empêcher la TP
            }

            SceneManager.LoadScene(targetSceneName);SceneManager.LoadScene(targetSceneName);
        }
    }

    private bool IsLifeRockInLeftHand()
    {
        Transform lifeRock = leftController.Find("LifeRock");
        return lifeRock != null; // true si l'objet est enfant
    }
}
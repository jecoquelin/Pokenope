using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportZone : MonoBehaviour
{
    [SerializeField] private string targetSceneName; // Nom de la scène de destination

    private void OnTriggerEnter(Collider other)
    {
        // Vérifie si c'est le joueur qui entre dans la zone
        if (other.CompareTag("Player"))
        {
            // Change de scène
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
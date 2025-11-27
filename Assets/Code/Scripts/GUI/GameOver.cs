using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject canva;
    public TextMeshProUGUI winnerText;
    public Button quitButton;
    public Button replayButton;

    [SerializeField] private string targetSceneName; // Nom de la scène de destination


    void Start()
    {
        canva.SetActive(false);
        quitButton.onClick.AddListener(QuitGame);
        replayButton.onClick.AddListener(RestartGame);
    }

    public void ShowGameOver(string message)
    {
        winnerText.text = message;
        canva.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quitter le jeu...");
        Application.Quit();
    }

    public void RestartGame()
    {
        Debug.Log("Restart le jeu...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SceneManager.LoadScene(targetSceneName);
    }
}

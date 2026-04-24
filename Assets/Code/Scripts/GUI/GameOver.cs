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
    [SerializeField] private string gameOverSceneName; // Nom de la scène de Game Over
    [SerializeField] private string victorySceneName; // Nom de la scène de Victoire
    [SerializeField] private bool activeOnStart = false;

    void Start()
    {
        canva.SetActive(activeOnStart);
        quitButton.onClick.AddListener(QuitGame);
        replayButton.onClick.AddListener(RestartGame);

        if (activeOnStart)
        {
            winnerText.text = GameSessionData.Message;
        }
    }

    public void ShowGameOver(string message, bool isVictory = false)
    {
        GameSessionData.IsVictory = isVictory;
        GameSessionData.Message = message;
        if (isVictory)
        {
            SceneManager.LoadScene(victorySceneName);
        }
        else
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
        // winnerText.text = message;
        // canva.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] Button gameOverButton;
    [SerializeField] string gameScene = "GameScene";

    private void Awake()
    {
        GameOverButton();
    }

    private void GameOverButton()
    {
        gameOverButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(gameScene);
        });
    }
}

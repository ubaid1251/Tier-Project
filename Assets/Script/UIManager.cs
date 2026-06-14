using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private GameObject gameOverPanel;

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }

    public void ShowGameOver()
    {
        SaveManager.DeleteSave();
        gameOverPanel.SetActive(true);
    }
}
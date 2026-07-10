using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject gameOverPanel;

    private int score = 0;
    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        // PlayerPrefs读取之前存的最高分（第一次玩返回0）
        highScoreText.text = "Best: " + PlayerPrefs.GetInt("HighScore", 0);
    }
     void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        { 
        Application.Quit();
        }
    }
    public void AddScore()
    {
        if (isGameOver) return;
        score++;
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return; 
        isGameOver = true;

        // PlayerPrefs保存最高分
        int best = PlayerPrefs.GetInt("HighScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("HighScore", score);  
            highScoreText.text = "Best: " + score;
        }

        gameOverPanel.SetActive(true);
        Time.timeScale = 0;  // 暂停游戏
    }

    public void Restart()
    {
        Time.timeScale = 1;   // 恢复时间
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);  // 重新加载场景
    }
}

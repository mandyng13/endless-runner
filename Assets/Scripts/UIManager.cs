using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Hearts")]
    public Image[] hearts;
    public Sprite heartFull;
    public Sprite heartHalf;
    public Sprite heartEmpty;


    [Header("UI Elements")]
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;


    [Header("Game Over Texts")]
    public TMP_Text scoreTextGameOver;
    public TMP_Text highscoreTextGameOver;
    
    public int currentScore = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {

        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);
        UpdateScoreText();
    }

    // ==== HEARTS ====
    public void UpdateHearts(float lives)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            float heartValue = lives - i;

            if (heartValue >= 1f)
            {
                hearts[i].sprite = heartFull;
            }
            else if (heartValue == 0.5f)
            {
                hearts[i].sprite = heartHalf;
            }
            else
            {
                hearts[i].sprite = heartEmpty;
            }
        }
    }

    // ==== COINS ====
    public void AddCoin(int amount)
    {
        currentScore += amount;
        UpdateScoreText();
        Debug.Log("Total Coins: " + currentScore);
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }

    public void SaveHighScore()
    {
        int oldHighscore = PlayerPrefs.GetInt("Highscore", 0);

        if (currentScore > oldHighscore)
        {
            PlayerPrefs.SetInt("Highscore", currentScore);
            PlayerPrefs.Save();
            Debug.Log("Neuer Highscore: " + currentScore);
        }
    }

    // ==== GAME OVER ====
    public void ShowGameOver()
    {
        SaveHighScore();

        if (scoreTextGameOver != null)
        {
            scoreTextGameOver.text = "Score: " + currentScore;
        }

        if (highscoreTextGameOver != null)
        {
            int hs = PlayerPrefs.GetInt("Highscore", 0);
            highscoreTextGameOver.text = "Highscore: " + hs;
        }

        MusicManager mm = FindFirstObjectByType<MusicManager>();
        mm.PlayMenuMusicOnGameOver();


        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // ==== PAUSE ====
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        MusicManager mm = FindFirstObjectByType<MusicManager>();
        mm.LowerGameMusicVolume();


        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        MusicManager mm = FindFirstObjectByType<MusicManager>();
        mm.RestoreGameMusicVolume();

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}

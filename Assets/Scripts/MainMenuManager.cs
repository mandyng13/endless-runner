using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TMP_Text highscoreText;

    void Start()
    {
        PlayerPrefs.Save();

        int highscore = PlayerPrefs.GetInt("Highscore", 0);

        if (highscoreText != null)
        {
            highscoreText.text = "Highscore: " + highscore;
        }

        FindFirstObjectByType<MusicManager>().PlayMenuMusic();
    }
    
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }

    public void ExitGame()
    {
        Debug.Log("Spiel wird beendet");
        Application.Quit();
    }
}

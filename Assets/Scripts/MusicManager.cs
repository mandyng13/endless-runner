using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public AudioSource menuMusic;
    public AudioSource gameMusic;

    private static MusicManager instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            PlayMenuMusic();
            Debug.Log("Szenenwechsel: " + scene.name);
        }
        else if (scene.name == "Main")
        {
            PlayGameMusic();
            Debug.Log("Szenenwechsel: " + scene.name);
        }
    }

    public void PlayMenuMusic()
    {
        if (gameMusic != null) gameMusic.Stop();

        if (menuMusic != null && !menuMusic.isPlaying)  menuMusic.Play();
    }

    public void PlayGameMusic()
    {
        if (menuMusic != null) menuMusic.Stop();

        if (gameMusic != null && !gameMusic.isPlaying) gameMusic.Play();
    }

    public void LowerGameMusicVolume()
    {
        if (gameMusic != null) gameMusic.volume = 0.3f;
    }

    public void RestoreGameMusicVolume()
    {
        if (gameMusic != null) gameMusic.volume = 1f;
    }

    public void PlayMenuMusicOnGameOver()
    {
        PlayMenuMusic();
    }

}
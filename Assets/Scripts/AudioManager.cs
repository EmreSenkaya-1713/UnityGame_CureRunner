using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Scene Musics")]
    public AudioClip mainMenuMusic;
    public AudioClip labMusic;
    public AudioClip forestMusic;
    public AudioClip highwayMusic;
    public AudioClip finalMusic;
    public AudioClip gameOverMusic;

    [Header("SFX")]
    public AudioClip potionCollectSound;
    public AudioClip shieldBreakSound;
    public AudioClip buttonClickSound;
    public AudioClip gameOverSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    public void PlayMusicForScene(string sceneName)
    {
        AudioClip selectedMusic = null;

        if (sceneName == "MainMenu")
            selectedMusic = mainMenuMusic;
        else if (sceneName == "LabScene")
            selectedMusic = labMusic;
        else if (sceneName == "ForestScene")
            selectedMusic = forestMusic;
        else if (sceneName == "HighwayScene")
            selectedMusic = highwayMusic;
        else if (sceneName == "TunnelScene")
            selectedMusic = finalMusic;
        else if (sceneName == "GameOverScene")
            selectedMusic = gameOverMusic;

        if (selectedMusic == null) return;

        if (musicSource.clip == selectedMusic) return;

        musicSource.clip = selectedMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayPotionSound()
    {
        if (potionCollectSound != null)
            sfxSource.PlayOneShot(potionCollectSound);
    }

    public void PlayShieldBreakSound()
    {
        if (shieldBreakSound != null)
            sfxSource.PlayOneShot(shieldBreakSound);
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
            sfxSource.PlayOneShot(buttonClickSound);
    }

    public void PlayGameOverSound()
    {
        if (gameOverSound != null)
            sfxSource.PlayOneShot(gameOverSound);
    }
}
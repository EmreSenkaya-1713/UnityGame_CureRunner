using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public float sceneDuration = 30f;
    public string nextSceneName;

    private float timer = 0f;
    private bool isTransitioning = false;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= sceneDuration && !isTransitioning)
        {
            isTransitioning = true;
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {

        if (GameData.Instance != null)
        {
            GameData.Instance.AddSceneBonus();
        }

        SceneManager.LoadScene(nextSceneName);
    }

    public float GetRemainingTime()
    {
        return Mathf.Max(0, sceneDuration - timer);
    }
}
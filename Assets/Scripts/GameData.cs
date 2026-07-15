using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    public float totalDistance = 0f;
    public int yellowPotionCount = 0;
    public int totalPotionCollected = 0;
    public bool shieldActive = false;
    public int completedScenes = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void AddYellowPotion()
    {
        totalPotionCollected++;

        if (!shieldActive)
        {
            yellowPotionCount++;

            if (yellowPotionCount >= 5)
            {
                yellowPotionCount = 5;
                shieldActive = true;
            }
        }
    }

    public void UseShield()
    {
        shieldActive = false;
        yellowPotionCount = 0;
    }

    public void AddSceneBonus()
    {
        completedScenes++;
    }

    public int CalculateScore()
    {
        return Mathf.FloorToInt(totalDistance)
             + (totalPotionCollected * 5)
             + (completedScenes * 100);
    }

    public void ResetData()
    {
        totalDistance = 0f;
        yellowPotionCount = 0;
        totalPotionCollected = 0;
        shieldActive = false;
        completedScenes = 0;
    }
}
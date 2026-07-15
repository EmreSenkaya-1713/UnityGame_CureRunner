using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    public TMP_Text distanceText;
    public TMP_Text shieldText;
    public TMP_Text potionText;

    public GameObject gameOverPanel;

    public float groundSpeed = 7f;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateHUD();
    }

    void Update()
    {
        

        GameData.Instance.totalDistance += groundSpeed * Time.deltaTime;

        UpdateHUD();
    }

    void UpdateHUD()
    {
        if (GameData.Instance == null) return;

        if (distanceText != null)
            distanceText.text = "Distance: " + Mathf.FloorToInt(GameData.Instance.totalDistance) + " m";

        if (shieldText != null)
            shieldText.text = GameData.Instance.shieldActive ? "Shield: ON" : "Shield: OFF";

        if (potionText != null)
            potionText.text = "Yellow Potion: " + GameData.Instance.yellowPotionCount + "/5";
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
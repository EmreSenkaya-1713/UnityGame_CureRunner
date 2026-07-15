using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TMP_Text scoreText;

    void Start()
    {
      

        int finalScore = GameData.Instance.CalculateScore();
        scoreText.text = "SCORE : " + finalScore;
    }
}
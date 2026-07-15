using UnityEngine;

public class Potion : MonoBehaviour
{
    public enum PotionType
    {
        Speed,
        YellowPotion
    }

    public PotionType type;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (GameData.Instance != null)
            {
                GameData.Instance.totalPotionCollected++;
            }

            if (type == PotionType.Speed)
            {
                player.ActivateSpeedBoost();
            }
            else if (type == PotionType.YellowPotion)
            {
                if (!GameData.Instance.shieldActive)
                {
                    GameData.Instance.yellowPotionCount++;

                    if (GameData.Instance.yellowPotionCount >= 5)
                    {
                        GameData.Instance.yellowPotionCount = 5;
                        player.CollectShieldPotion();
                    }
                }
            }

            gameObject.SetActive(false);
        }
    }
}
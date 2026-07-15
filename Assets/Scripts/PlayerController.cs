using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Green Potion")]
    public float normalSpeed = 7f;
    public float boostedSpeed = 10f;
    public float boostDuration = 3f;

    private float boostTimer = 0f;

    [Header("Lane")]
    public float laneDistance = 3f;
    public float moveSpeed = 10f;
    private int currentLane = 1;

    [Header("Jump")]
    public float jumpForce = 14f;
    public float gravity = -25f;
    private float verticalVelocity;
    private bool isGrounded = true;

    [Header("Slide")]
    public float slideDuration = 0.5f;
    private bool isSliding = false;
    private float slideTimer;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (boostTimer > 0)
        {
            boostTimer -= Time.deltaTime;

            if (GroundManager.Instance != null)
                GroundManager.Instance.speed = boostedSpeed;
        }
        else
        {
            if (GroundManager.Instance != null)
                GroundManager.Instance.speed = normalSpeed;
        }

        if (Input.GetKeyDown(KeyCode.A) && currentLane > 0)
            currentLane--;

        if (Input.GetKeyDown(KeyCode.D) && currentLane < 2)
            currentLane++;

        if (Input.GetKeyDown(KeyCode.W) && isGrounded && !isSliding)
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.S) && !isSliding && isGrounded)
        {
            isSliding = true;
            slideTimer = slideDuration;
            transform.localScale = new Vector3(
                originalScale.x,
                originalScale.y / 2f,
                originalScale.z
            );
        }

        verticalVelocity += gravity * Time.deltaTime;

        float targetX = (currentLane - 1) * laneDistance;
        float newX = Mathf.MoveTowards(transform.position.x, targetX, moveSpeed * Time.deltaTime);
        float newY = transform.position.y + verticalVelocity * Time.deltaTime;

        if (newY <= 1.1f)
        {
            newY = 1.1f;
            verticalVelocity = 0f;
            isGrounded = true;
        }

        if (isSliding)
        {
            slideTimer -= Time.deltaTime;

            if (slideTimer <= 0)
            {
                isSliding = false;
                transform.localScale = originalScale;
            }
        }

        transform.position = new Vector3(newX, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            if (GameData.Instance != null && GameData.Instance.shieldActive)
            {
                GameData.Instance.shieldActive = false;
                GameData.Instance.yellowPotionCount = 0;

                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayShieldBreakSound();

                Debug.Log("Shield kullanýldý, ölmedin!");

                other.gameObject.SetActive(false);

                return;
            }

            Debug.Log("ÖLDÜN");

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGameOverSound();

            Time.timeScale = 1f;
            SceneManager.LoadScene("GameOverScene");
        }

        if (other.CompareTag("Potion"))
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPotionSound();

            Destroy(other.gameObject);

        }
    }

    public void ActivateSpeedBoost()
    {
        boostTimer = boostDuration;

        if (GroundManager.Instance != null)
            GroundManager.Instance.speed = boostedSpeed;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPotionSound();
    }

    public void CollectShieldPotion()
    {
        if (GameData.Instance != null)
        {
            GameData.Instance.shieldActive = true;
            GameData.Instance.yellowPotionCount = 5;
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPotionSound();

        Debug.Log("Shield ON");
    }
}
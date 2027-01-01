using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerLives : MonoBehaviour
{
    [SerializeField] private int startingLives = 3;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverText;

    private int lives;
    private float aliveTime;
    private bool isDead;
    public int Score => Mathf.FloorToInt(aliveTime);
    private InputAction restartAction;

    private void Awake()
    {
        lives = startingLives;

        restartAction = new InputAction(
            name: "Restart",
            type: InputActionType.Button
        );
        restartAction.AddBinding("<Keyboard>/enter");
        restartAction.AddBinding("<Keyboard>/space");

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        UpdateScoreDisplay();

    }

    private void OnEnable()
    {
        restartAction.Enable();
    }

    private void OnDisable()
    {
        restartAction.Disable();
    }

    private void OnDestroy()
    {
        restartAction.Dispose();
    }

    private int displayedScore = -1;

    private void Update()
    {
        if (!isDead)
        {
            aliveTime += Time.deltaTime;

            if (Score != displayedScore)
                UpdateScoreDisplay();
        }

        if (isDead && restartAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void UpdateScoreDisplay()
    {
        displayedScore = Score;

        if (scoreText != null)
            scoreText.text = "Score: " + Score;
    }

    public void LoseLife()
    {
        if (isDead)
            return;

        lives--;
        Debug.Log("Lives remaining: " + lives);

        if (lives <= 0)
        {
            isDead = true;

            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null)
                controller.enabled = false;

            foreach (BulletSpawner spawner in FindObjectsByType<BulletSpawner>())
                spawner.enabled = false;

            if (gameOverText != null)
            {
                gameOverText.text = "GAME OVER\nPress Enter or Space to restart";
                gameOverText.gameObject.SetActive(true);
            }
        }
    }
}

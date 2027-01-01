using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerLives : MonoBehaviour
{
    [SerializeField] private int startingLives = 3;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverText;

    private int lives;
    private float aliveTime;
    public int Score => Mathf.FloorToInt(aliveTime * 10f);
    private bool isDead;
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

        UpdateLivesDisplay();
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

    private void UpdateLivesDisplay()
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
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
        UpdateLivesDisplay();

        if (lives <= 0)
        {
            isDead = true;
            HidePlayer();

            // Disable movement controls on death
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null)
                controller.enabled = false;

            // Stop spawning bullets after player dies
            foreach (BulletSpawner spawner in FindObjectsByType<BulletSpawner>())
                spawner.enabled = false;

            // Kill remaining bullets in scene
            foreach (EnemyBullet bullet in FindObjectsByType<EnemyBullet>())
            {
                Destroy(bullet.gameObject);
            }

            if (gameOverText != null)
            {
                gameOverText.text = "GAME OVER...\nPress ENTER or SPACE to restart";
                gameOverText.gameObject.SetActive(true);
            }
        }

    }

    // Hides player sprite after they die
    private void HidePlayer()
    {
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>(true))
            sprite.enabled = false;

        foreach (Collider2D playerCollider in GetComponentsInChildren<Collider2D>(true))
            playerCollider.enabled = false;
    }
}

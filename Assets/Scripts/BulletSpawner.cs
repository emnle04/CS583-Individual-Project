using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Transform player;
    [SerializeField] private PlayerLives playerLives;

    [Header("Spawn timing")]
    [SerializeField] private float startingMinInterval = 0.8f;
    [SerializeField] private float startingMaxInterval = 1.4f;
    [SerializeField] private float fastestInterval = 0.25f;
    [SerializeField] private float intervalDecreasePerSecond = 0.01f;
    [SerializeField] private float edgeOffset = 0.05f;

    [Header("Bullet variation")]
    [SerializeField] private float startingMinSpeed = 3f;
    [SerializeField] private float startingMaxSpeed = 5f;
    [SerializeField] private float speedIncreasePerSecond = 0.05f;
    [SerializeField, Range(0f, 180f)] private float aimSpreadDegrees = 25f;
    [SerializeField] private float bulletLifetime = 8f;

    private float timer;

    // Spawn a bullet when enough time has passed, then restart timer
    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnBullet();
            timer = Random.Range(CurrentMinInterval(), CurrentMaxInterval());
        }
    }

    // Calculate minimum interval based on how long the player has been alive
    private float CurrentMinInterval()
    {
        float secondsPassed = playerLives.Score / 10f;

        return Mathf.Max(
            fastestInterval, startingMinInterval - secondsPassed * intervalDecreasePerSecond
        );
    }

    // Similar calculation as minimum, used for the interval ceiling instead
    private float CurrentMaxInterval()
    {
        return Mathf.Max(
            CurrentMinInterval(), startingMaxInterval - playerLives.Score / 10f * intervalDecreasePerSecond
        );
    }

    // Use player position, side of screen, and angle offset to spawn a bullet aimed towards the player
    private void SpawnBullet()
    {
        Vector2 viewportPosition = GetRandomEdgePosition();
        float cameraDepth = -gameCamera.transform.position.z;

        Vector3 spawnPosition = gameCamera.ViewportToWorldPoint(
            new Vector3(viewportPosition.x, viewportPosition.y, cameraDepth)
        );
        spawnPosition.z = 0f;

        GameObject bulletObject = Instantiate(
            bulletPrefab, spawnPosition, Quaternion.identity
        );

        Vector2 direction = (Vector2)(player.position - spawnPosition);
        float angle = Random.Range(-aimSpreadDegrees, aimSpreadDegrees);
        direction = Rotate(direction.normalized, angle);

        float secondsPassed = playerLives.Score / 10f;
        float speedIncrease = secondsPassed * speedIncreasePerSecond;

        float speed = Random.Range(
            startingMinSpeed + speedIncrease,
            startingMaxSpeed + speedIncrease
        );

        bulletObject.GetComponent<EnemyBullet>().Initialize(direction, speed, bulletLifetime);
    }

    // Pick a side (top, bottom, left, right) to spawn a bullet on
    private Vector2 GetRandomEdgePosition()
    {
        float x = Random.Range(0f, 1f);
        float y = Random.Range(0f, 1f);

        switch (Random.Range(0, 4))
        {
            case 0: y = 1f + edgeOffset; break;
            case 1: y = -edgeOffset; break;
            case 2: x = -edgeOffset; break;
            case 3: x = 1f + edgeOffset; break;
        }

        return new Vector2(x, y);
    }

    // Pick a direction (in radians) to aim a bullet at
    // In practice, this slightly randomizes where bullets are shot at
    private static Vector2 Rotate(Vector2 vector, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);

        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        );
    }
}

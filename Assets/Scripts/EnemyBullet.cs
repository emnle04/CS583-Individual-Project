using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private float lifetime;

    public void Initialize(Vector2 newDirection, float newSpeed, float newLifetime)
    {
        direction = newDirection.normalized;
        speed = newSpeed;
        lifetime = newLifetime;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerLives lives = other.GetComponent<PlayerLives>();

        if (lives != null)
            lives.LoseLife();

        Destroy(gameObject);
    }
}

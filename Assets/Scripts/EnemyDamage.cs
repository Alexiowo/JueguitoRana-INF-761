using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private float bounceForce = 10f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();

            // 📌 Detectar si viene desde arriba
            if (collision.transform.position.y > transform.position.y + 0.5f)
            {
                // 💀 Matar enemigo
                Destroy(gameObject);

                // 🚀 Rebote del jugador
                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
                }
            }
            else
            {
                // 💔 Daño normal
                if (health != null)
                {
                    health.TakeDamage(transform.position);
                }
            }
        }
    }
}

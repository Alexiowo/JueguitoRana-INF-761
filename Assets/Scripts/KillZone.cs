using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage();

            // 🔥 SOLO respawnea si sigue vivo
            if (GameManager.Instance.GetLives() > 0)
            {
                collision.transform.position = respawnPoint.position;

                Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                }
            }
        }
    }
    public void SetRespawnPoint(Vector3 newPosition)
    {
        respawnPoint.position = newPosition + Vector3.up * 1f;
    }
}


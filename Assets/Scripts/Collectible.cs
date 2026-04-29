using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private ItemData data;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (data.pointValue > 0)
            {
                GameManager.Instance.AddScore(data.pointValue);
            }
            else
            {
                GameManager.Instance.AddLife();
            }

            Destroy(gameObject);
        }
    }
}


using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private string nextLevelName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (nextLevelName == "MainMenu")
            {
                FindFirstObjectByType<UIManager>().ShowWin();
            }
            else
            {
                SceneManager.LoadScene(nextLevelName);
            }
        }
    }
}
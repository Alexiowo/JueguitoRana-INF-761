using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private int maxLives = 3;

    private int currentScore;
    private int currentLives;

    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnLivesChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
    }

    public void TakeDamage()
    {
        currentLives--;
        OnLivesChanged?.Invoke(currentLives);

        if (currentLives <= 0)
        {
            FindFirstObjectByType<UIManager>().ShowGameOver();
        }
    }

    public void AddLife()
    {
        currentLives++;
        OnLivesChanged?.Invoke(currentLives);
    }
    public void InitializeGame()
    {
        currentLives = maxLives;
        currentScore = 0;

        OnLivesChanged?.Invoke(currentLives);
        OnScoreChanged?.Invoke(currentScore);
    }
    public int GetLives()
    {
        return currentLives;
    }
    public int GetScore()
    {
        return currentScore;
    }

}
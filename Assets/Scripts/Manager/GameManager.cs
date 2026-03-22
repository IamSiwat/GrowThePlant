using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Game state manager — ติดบน SceneManager หรือ Empty GameObject
/// ควบคุม state รวมของเกม: playing, win, pause
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Win Condition")]
    [Tooltip("จำนวนต้นที่ต้องโตถึง level สูงสุดจึงจะชนะ")]
    [SerializeField] private int plantsToWin = 3;

    [Header("Events")]
    public UnityEvent OnGameWin;
    public UnityEvent OnGameStart;

    private int fullyGrownCount = 0;
    private bool gameOver = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        OnGameStart?.Invoke();
        Debug.Log("[GameManager] 🌱 Game Started");
    }

    /// <summary>
    /// เรียกจาก PlantGrowthManager.OnPlantFullyGrown
    /// </summary>
    public void NotifyPlantFullyGrown()
    {
        if (gameOver) return;
        fullyGrownCount++;
        Debug.Log($"[GameManager] ✅ ต้นโตสุด {fullyGrownCount}/{plantsToWin}");

        if (fullyGrownCount >= plantsToWin)
        {
            gameOver = true;
            Debug.Log("[GameManager] 🎉 WIN!");
            OnGameWin?.Invoke();
        }
    }

    public void RestartGame()
    {
        fullyGrownCount = 0;
        gameOver = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}

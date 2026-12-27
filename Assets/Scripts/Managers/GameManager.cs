using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [SerializeField] private int startingScore = 0;
    private int currentScore = 0;
    private int coinsCollected = 0;
    private bool isGameActive = true;
    private bool hasShield = false;
    private float distanceTraveled = 0f;
    private int bonusScore = 0;
    [SerializeField] private PlayerController player;
    [SerializeField] private UIManager uiManager;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        Time.timeScale = 1f;
    }
    
    private void Start()
    {
        currentScore = startingScore;
    }
    
    private void Update()
    {
        if (isGameActive && player != null)
        {
            distanceTraveled += player.ForwardSpeed * Time.deltaTime;
            currentScore = startingScore + bonusScore + (int)(distanceTraveled / 10);
        }
    }
    
    public void AddScore(int amount)
    {
        if (isGameActive)
        {
            bonusScore += amount;
            currentScore += amount;
        }
    }
    
    public void CollectCoin()
    {
        coinsCollected++;
        AddScore(10);
    }
    
    public void ActivateShield()
    {
        hasShield = true;
        if (uiManager != null)
        {
            uiManager.ShowShieldActive();
        }
    }
    
    public bool HasShield()
    {
        return hasShield;
    }
    
    public void RemoveShield()
    {
        hasShield = false;
        if (uiManager != null)
        {
            uiManager.HideShield();
        }
    }
    
    public void GameOver()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }
    
    public int GetScore() => currentScore;
    public int GetCoins() => coinsCollected;
    public bool IsGameActive() => isGameActive;
    public float GetDistance() => distanceTraveled;
}

using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public TMP_Text timeText;
    public TMP_Text coinText;
    public TMP_Text livesText;
    public GameObject lifeScreen;

    public int world { get; private set; } = 1;
    public int stage { get; private set; } = 1;
    public int lives { get; private set; } = 3;
    public int coins { get; private set; } = 0;

    public float timeRemaining = 200f;
    private bool timeUp;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Update()
    {
        if (!timeUp)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                timeUp = true;
                SoundManager.PlayTimeUp();
                ResetLevel(3f);
            }
        }

        if (timeText != null)
        {
            timeText.text = Mathf.CeilToInt(timeRemaining).ToString();
        }

        if (coinText != null)
        {
            coinText.text = "Coins: " + coins;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
        NewGame();
    }

    public void NewGame()
    {
        lives = 3;
        coins = 0;
        timeRemaining = 200f;
        timeUp = false;

        LoadLevel(1, 1);
    }

    public void GameOver()
    {
        NewGame();
    }

    public void LoadLevel(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        if (lifeScreen != null) lifeScreen.SetActive(false);
        
        SceneManager.LoadScene($"{world}-{stage}");
    }

    public void NextLevel()
    {
        LoadLevel(world, stage + 1);
    }

    public void ResetLevel(float delay)
    {
        CancelInvoke(nameof(ShowLifeScreen));
        Invoke(nameof(ShowLifeScreen), delay);
    }

    private void ShowLifeScreen()
    {
        lives--;

        if (lives > 0)
        {
            if (lifeScreen != null) lifeScreen.SetActive(true);
            if (livesText != null) livesText.text = "× " + lives;

            CancelInvoke(nameof(ReloadCurrentLevel));
            Invoke(nameof(ReloadCurrentLevel), 2f);
        }
            else
        {
            GameOver();
        }
    }

    private void ReloadCurrentLevel()
    {
        LoadLevel(world, stage);
    }

    public void AddCoin()
    {
        coins++;

        if (coins == 100)
        {
            coins = 0;
            AddLife();
        }
    }

    public void AddLife()
    {
        lives++;
    }
}

// hier regel je de score, miss, timer, win of lose en shoot geluid.

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI missText;
    public TextMeshProUGUI timerText;
    public GameObject endPanel;
    public TextMeshProUGUI endText;

    [Header("Win/Lose regels")]
    public int winScore = 15;
    public int maxMisses = 10;
    public float roundTime = 30f;

    [Header("Spawner")]
    public TargetSpawner spawner;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    private int score = 0;
    private int misses = 0;
    private float timeLeft;
    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeLeft = roundTime;

        if (endPanel != null)
            endPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (gameEnded) return;

        // laser geluid bij klikken
        if (Input.GetMouseButtonDown(0))
        {
            if (audioSource != null && shootSound != null)
                audioSource.PlayOneShot(shootSound);
        }

        // timer
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0) timeLeft = 0;

        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);

        // win/lose checks
        if (score >= winScore) EndGame(true);
        if (misses >= maxMisses) EndGame(false);
        if (timeLeft <= 0) EndGame(false);
    }

    public void AddScore()
    {
        if (gameEnded) return;

        score++;
        UpdateUI();
    }

    public void AddMiss()
    {
        if (gameEnded) return;

        misses++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (missText != null) missText.text = "Miss: " + misses;
    }

    void EndGame(bool win)
    {
        if (gameEnded) return;
        gameEnded = true;

        // stop spawner
        if (spawner != null)
            spawner.CancelInvoke();

        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // end panel
        if (endPanel != null) endPanel.SetActive(true);

        if (endText != null)
        {
            endText.text = win ? "YOU WIN!" : "YOU LOSE!";
            endText.color = win ? Color.green : Color.red;   
        }
    }

    // UI knoppen
    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }

    // voor difficulty
    public int GetScore()
    {
        return score;
    }
}
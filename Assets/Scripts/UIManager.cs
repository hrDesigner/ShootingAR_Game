using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI Texts (assign in Inspector)")]
    public TextMeshProUGUI shotsLeftText;
    public TextMeshProUGUI enemiesLeftText;

    [Header("UI root (group) to show/hide")]
    public GameObject uiRoot;

    [Header("Restart")]
    public Button restartButton;      // assign restart button here
    public GameObject winMessagePanel; // optional: a panel or text that says "You Win"

    private int shotsLeft = 20;
    private int enemiesLeft = 7;

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
    }

    void Start()
    {
        // Hide UI and restart at start (hint handled elsewhere)
        if (uiRoot != null) uiRoot.SetActive(false);

        if (winMessagePanel != null) winMessagePanel.SetActive(false);

        // Hide restart button initially
        if (restartButton != null) restartButton.gameObject.SetActive(false);

        UpdateUI();
    }

    public void Show()
    {
        if (uiRoot != null) uiRoot.SetActive(true);
        UpdateUI();
    }

    public void Hide()
    {
        if (uiRoot != null) uiRoot.SetActive(false);
    }

    public void SetShotsLeft(int value)
    {
        shotsLeft = Mathf.Max(0, value);
        UpdateUI();
    }

    public void SetEnemiesLeft(int value)
    {
        enemiesLeft = Mathf.Max(0, value);
        UpdateUI();
    }

    public void ReduceShots()
    {
        shotsLeft = Mathf.Max(0, shotsLeft - 1);
        UpdateUI();
    }

    public void ReduceEnemies()
    {
        enemiesLeft = Mathf.Max(0, enemiesLeft - 1);
        UpdateUI();
        if (enemiesLeft == 0)
        {
            OnAllEnemiesDestroyed();
        }
    }

    private void UpdateUI()
    {
        if (shotsLeftText != null) shotsLeftText.text = "Shots Left: " + shotsLeft;
        if (enemiesLeftText != null) enemiesLeftText.text = "Enemies Left: " + enemiesLeft;
    }

    // Called when all enemies are gone
    void OnAllEnemiesDestroyed()
    {
        // show optional win message
        if (winMessagePanel != null) winMessagePanel.SetActive(true);

        // show restart button
        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
    }

    // Hook this method to the Restart Button OnClick (or assign via code)
    public void RestartLevel()
    {
        // Optional: play an animation/sound here
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

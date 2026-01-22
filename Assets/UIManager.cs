using UnityEngine;
using UnityEngine.UI; // Cần thư viện này để dùng Text và Slider
using UnityEngine.SceneManagement; // Cần thư viện này để reload game

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI Components")]
    public Slider healthSlider;
    public Text scoreText;
    public GameObject gameOverPanel;

    private int score = 0;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    // Cập nhật thanh máu (Gọi từ PlayerStats)
    public void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    // Cộng điểm (Gọi từ Enemy khi chết)
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    // Hiện bảng Game Over
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Dừng thời gian game lại
    }

    // Hàm cho nút "Chơi lại"
    public void ReplayGame()
    {
        Time.timeScale = 1f; // Mở lại thời gian
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Load lại màn chơi hiện tại
    }
}
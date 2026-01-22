using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public ShipData shipData;

    [Header("Chỉ số thực tế")]
    public int currentLevel = 1;
    public int currentDamage;
    public int currentHealth;
    public int maxHealth; // Biến lưu máu tối đa để tính % thanh máu

    void Start()
    {
        // 1. Load dữ liệu
        currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);

        // 2. Tính toán chỉ số
        currentDamage = shipData.baseDamage + (currentLevel * 10);
        maxHealth = shipData.baseHealth + (currentLevel * 50);

        // 3. Set máu đầy lúc vào game
        currentHealth = maxHealth;

        // 4. Cập nhật hình ảnh & UI lần đầu
        GetComponent<SpriteRenderer>().sprite = shipData.shipSprite;

        // Gọi UI cập nhật ngay lập tức
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    // --- HÀM MỚI: NHẬN SÁT THƯƠNG ---
    // Hàm này sẽ được gọi từ Đạn của quái hoặc khi đâm vào quái
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Người chơi bị bắn! Máu còn: " + currentHealth);

        // Cập nhật thanh máu trên UI
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateHealthBar(currentHealth, maxHealth);
        }

        // Kiểm tra chết
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("PLAYER DEAD!");
        // Gọi bảng Game Over hiện lên
        if (UIManager.instance != null)
        {
            UIManager.instance.ShowGameOver();
        }

        // Ẩn máy bay đi (giả vờ nổ)
        gameObject.SetActive(false);
        // Hoặc tạo hiệu ứng nổ: Instantiate(explosionPrefab, transform.position...);
    }

    // Hàm Cheat để test nâng cấp (giữ nguyên nếu bạn muốn dùng)
    public void UpgradeShip()
    {
        currentLevel++;
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        PlayerPrefs.Save();
        // Recalculate stats logic...
        // (Để đơn giản đoạn này bạn có thể copy lại logic tính stats ở Start)
    }
}
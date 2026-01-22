using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner instance; // Singleton để các quái gọi tới

    [Header("Cài đặt Prefab")]
    public GameObject enemyPrefab;
    public GameObject bossPrefab;

    [Header("Cấu hình Spawn")]
    public float spawnRate = 2f;
    public float minX = -2.2f, maxX = 2.2f;

    [Header("Logic Vòng Lặp & Độ Khó")]
    public int enemiesPerWave = 10; // Số quái nhỏ mỗi đợt
    public float difficultyMultiplier = 1.0f; // Hệ số khó (Mặc định 100%)

    private int currentEnemyCount = 0;
    private bool isBossPhase = false; // Đang đánh boss hay đánh quái?
    private float nextSpawnTime = 0f;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Update()
    {
        // Nếu đang đánh Boss thì dừng spawn quái nhỏ
        if (isBossPhase) return;

        if (Time.time > nextSpawnTime)
        {
            // Kiểm tra: Nếu đã thả đủ quái nhỏ -> Gọi Boss
            if (currentEnemyCount >= enemiesPerWave)
            {
                SpawnBoss();
            }
            else
            {
                SpawnEnemy();
            }

            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(minX, maxX);
        // Spawn cao hẳn lên (Y=12) để có không gian bay vào
        Vector2 spawnPos = new Vector2(randomX, 12f);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        currentEnemyCount++;
    }

    void SpawnBoss()
    {
        isBossPhase = true; // Chặn không cho spawn quái nhỏ nữa

        Vector2 bossPos = new Vector2(0, 13f);
        GameObject boss = Instantiate(bossPrefab, bossPos, Quaternion.identity);

        // Báo cho Boss biết đây là Boss (để khi chết nó gọi hàm OnBossDied)
        EnemyController bossScript = boss.GetComponent<EnemyController>();
        if (bossScript != null)
        {
            bossScript.isBoss = true;
        }

        Debug.Log("BOSS XUẤT HIỆN! Độ khó hiện tại: " + difficultyMultiplier);
    }

    // Hàm này được gọi khi Boss chết
    public void OnBossDied()
    {
        Debug.Log("Boss đã chết! Chuẩn bị đợt sau.");

        // 1. Tăng độ khó thêm 300%
        difficultyMultiplier += 3.0f;

        // 2. Reset lại đếm quái
        currentEnemyCount = 0;

        // 3. Kết thúc pha Boss, quay lại spawn quái nhỏ
        isBossPhase = false;
    }
}
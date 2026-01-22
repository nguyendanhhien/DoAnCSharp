using System.Collections;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Transform[] firePoints;

    [Header("Cài đặt mặc định")]
    public float normalFireRate = 0.3f;

    [Header("Animation")]
    public Animator animator; // <--- THÊM BIẾN NÀY (Kéo component Animator của Player vào đây)

    private float currentFireRate;
    private bool isFrenzy = false;
    private PlayerStats stats;

    void Start()
    {
        stats = GetComponent<PlayerStats>();
        // Tự động tìm Animator nếu quên kéo
        if (animator == null) animator = GetComponent<Animator>();

        currentFireRate = normalFireRate;
        StartCoroutine(AutoShootRoutine());
    }

    public void ActivateFrenzy()
    {
        if (!isFrenzy)
        {
            StartCoroutine(FrenzyRoutine());
        }
    }

    IEnumerator FrenzyRoutine()
    {
        isFrenzy = true;

        // 1. KÍCH HOẠT ANIMATION BIẾN HÌNH
        if (animator != null) animator.SetBool("IsFrenzy", true);

        // Tăng tốc độ bắn
        currentFireRate = stats.shipData.frenzyFireRate;
        Debug.Log("BẠO TẨU KÍCH HOẠT! BIẾN HÌNH!");

        // Giữ trạng thái bạo tẩu trong 10 giây
        // (Trong lúc này Animation sẽ tự chạy từ Transform -> FrenzyIdle)
        yield return new WaitForSeconds(10f);

        isFrenzy = false;

        // 2. KÍCH HOẠT ANIMATION TRỞ VỀ (DETRANSFORM)
        if (animator != null) animator.SetBool("IsFrenzy", false);

        // Trả về tốc độ thường
        currentFireRate = normalFireRate;
        Debug.Log("Hết bạo tẩu. Trở về dạng thường.");
    }

    IEnumerator AutoShootRoutine()
    {
        // (Giữ nguyên code cũ của bạn đoạn này)
        while (true)
        {
            foreach (Transform point in firePoints)
            {
                GameObject bullet = ObjectPool.instance.GetPooledObject();
                if (bullet != null)
                {
                    bullet.transform.position = point.position;
                    bullet.transform.rotation = point.rotation;
                    bullet.SetActive(true);

                    BulletData bulletData = bullet.GetComponent<BulletData>();
                    SpriteRenderer bulletSprite = bullet.GetComponent<SpriteRenderer>();

                    if (stats != null && bulletData != null)
                    {
                        if (isFrenzy)
                        {
                            // Đạn bạo tẩu
                            bulletSprite.sprite = stats.shipData.frenzyBullet;
                            bulletData.SetDamage(stats.currentDamage * 2);
                        }
                        else
                        {
                            // Đạn thường
                            bulletSprite.sprite = stats.shipData.normalBullet;
                            bulletData.SetDamage(stats.currentDamage);
                        }
                    }
                }
            }
            yield return new WaitForSeconds(currentFireRate);
        }
    }
}
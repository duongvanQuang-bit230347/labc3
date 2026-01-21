using UnityEngine;

public class GameOverObserver : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject gameOverUI;

    void Start()
    {
        // 1️⃣ ẨN GAME OVER LÚC ĐẦU
        gameOverUI.SetActive(false);

        // 2️⃣ ĐĂNG KÝ LẮNG NGHE EVENT
        playerHealth.OnHealthChanged += OnHealthChanged;
    }

    void OnHealthChanged(int hp)
    {
        if (hp <= 0)
        {
            gameOverUI.SetActive(true);
            Debug.Log("GAME OVER TRIGGERED");
        }
    }

    void OnDestroy()
    {
        // 3️⃣ HỦY ĐĂNG KÝ (tránh lỗi)
        playerHealth.OnHealthChanged -= OnHealthChanged;
    }
}

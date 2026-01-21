using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public TextMeshProUGUI hpText;
    public GameObject gameOverUI;

    public void UpdateHP(int hp)
    {
        hpText.text = "HP: " + hp;

        if (hp <= 0)
        {
            gameOverUI.SetActive(true);
        }
    }
}


using TMPro;
using UnityEngine;

public class UIHealthObserver : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TextMeshProUGUI hpText;

    void Start()
    {
        playerHealth.OnHealthChanged += UpdateHP;
    }

    void UpdateHP(int hp)
    {
        hpText.text = "HP: " + hp;
    }

    void OnDestroy()
    {
        playerHealth.OnHealthChanged -= UpdateHP;
    }
}

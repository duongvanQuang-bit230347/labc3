using UnityEngine;

public class HealthAudioObserver : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public AudioSource audioSource;

    void Start()
    {
        playerHealth.OnHealthChanged += PlaySound;
    }

    void PlaySound(int hp)
    {
        audioSource.Play();
    }

    void OnDestroy()
    {
        playerHealth.OnHealthChanged -= PlaySound;
    }
}

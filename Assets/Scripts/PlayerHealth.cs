using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 100;
    public event Action<int> OnHealthChanged;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            hp -= 10;
            hp = Mathf.Max(hp, 0);

            Debug.Log("HP: " + hp);
            OnHealthChanged?.Invoke(hp);
        }
    }
}

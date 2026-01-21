using UnityEngine;
using UnityEngine.Events;

public class PlayerHealthUE : MonoBehaviour
{
    public int hp = 100;
    public UnityEvent<int> OnHealthChanged;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            hp -= 10;
            Debug.Log("HP: " + hp);
            OnHealthChanged.Invoke(hp);
        }
    }
}

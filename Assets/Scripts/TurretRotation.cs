using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    public bool smooth = true;

    void Update()
    {
        Vector3 dir = target.position - transform.position;
        Quaternion lookRot = Quaternion.LookRotation(dir);

        if (smooth)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, lookRot, speed * Time.deltaTime);
        else
            transform.rotation = lookRot;
    }
}

using UnityEngine;
using UnityEngine.UI;

public class RotateToMouse3D : MonoBehaviour
{
    public Text angleText;   // 👈 thêm dòng này

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 dir = hitPoint - transform.position;

            float angle = Vector3.SignedAngle(
                Vector3.forward,
                dir,
                Vector3.up
            );

            transform.rotation = Quaternion.Euler(0, angle, 0);

            // 👉 HIỂN THỊ GÓC TRÊN UI
            if (angleText != null)
            {
                angleText.text = "Angle: " + angle.ToString("F1") + "°";
            }

            // Console log (giữ hoặc bỏ đều được)
            Debug.Log("Rotate Angle (Y): " + angle.ToString("F2"));
        }
    }
}

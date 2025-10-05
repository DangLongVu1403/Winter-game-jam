using UnityEngine;
using UnityEngine.UI;

public class TargetCar : MonoBehaviour
{
    public Transform target;        // Vật thể mục tiêu (xe)
    public Camera cam;              // Camera
    public RectTransform arrowUI;   // UI mũi tên (Image/Canvas)

    [SerializeField] private float edgeOffset = 50f; // khoảng cách từ mép màn hình

    void Update()
    {
        if (target == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(target.position);

        // Nếu target nằm trong màn hình => ẩn mũi tên
        if (screenPos.z > 0 &&
            screenPos.x > 0 && screenPos.x < Screen.width &&
            screenPos.y > 0 && screenPos.y < Screen.height)
        {
            arrowUI.gameObject.SetActive(false);
        }
        else
        {
            arrowUI.gameObject.SetActive(true);

            // Vector từ tâm màn hình tới target
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            Vector3 dir = (screenPos - screenCenter).normalized;

            // Góc xoay mũi tên
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            arrowUI.rotation = Quaternion.Euler(0, 0, angle - 90f);

            // Tính vị trí mũi tên sát rìa màn hình, cách mép edgeOffset
            float m = dir.y / dir.x;
            Vector3 arrowPos = screenCenter;

            if (dir.x > 0) // bên phải
                arrowPos.x = Screen.width - edgeOffset;
            else           // bên trái
                arrowPos.x = edgeOffset;

            arrowPos.y = screenCenter.y + m * (arrowPos.x - screenCenter.x);

            // Nếu vượt quá trên/dưới thì kẹp lại
            if (arrowPos.y > Screen.height - edgeOffset)
            {
                arrowPos.y = Screen.height - edgeOffset;
                arrowPos.x = screenCenter.x + (arrowPos.y - screenCenter.y) / m;
            }
            else if (arrowPos.y < edgeOffset)
            {
                arrowPos.y = edgeOffset;
                arrowPos.x = screenCenter.x + (arrowPos.y - screenCenter.y) / m;
            }

            arrowUI.position = arrowPos;
        }
    }
}

using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform body;   // Thân nhân vật
    [SerializeField] private Transform gun;    // Súng

    [Header("Config")]
    [SerializeField] private float bodyTiltMax = 15f;   // Độ nghiêng tối đa của thân
    [SerializeField] private float bodyTiltSpeed = 10f; // Tốc độ nghiêng thân

    private Vector3 moveDir;

    void Update()
    {
        Aim();
    }

    void Aim()
    {
        // Lấy vị trí chuột
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 aimDir = (mousePos - transform.position).normalized;

        // 1. Flip nhân vật theo hướng chuột
        if (aimDir.x < 0)
            transform.localScale = new Vector3(-0.3f, 0.3f, 1); // nhìn trái
        else
            transform.localScale = new Vector3(0.3f, 0.3f, 1);  // nhìn phải

        // 2. Xoay thân "nghiêng nhẹ" theo hướng chuột
        float angleToMouse = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        float targetTilt = Mathf.Clamp(angleToMouse, -bodyTiltMax, bodyTiltMax);
        float smoothTilt = Mathf.LerpAngle(body.localEulerAngles.z, targetTilt, Time.deltaTime * bodyTiltSpeed);
        body.localRotation = Quaternion.Euler(0, 0, smoothTilt);

        // 3. Súng xoay thẳng đến chuột
        Vector3 gunDir = mousePos - gun.position;
        float gunAngle = Mathf.Atan2(gunDir.y, gunDir.x) * Mathf.Rad2Deg;
        gun.rotation = Quaternion.Euler(0, 0, gunAngle);
    }
}

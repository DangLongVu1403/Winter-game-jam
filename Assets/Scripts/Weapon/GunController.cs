using UnityEngine;

public class GunController : MonoBehaviour
{
    [SerializeField] private float offset = 92f;

    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = mousePosition - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + offset;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}

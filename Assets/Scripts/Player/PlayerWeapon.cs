using UnityEngine;
using Bardent.Weapon;

namespace Bardent.Player
{
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour currentWeaponComponent;
        [SerializeField] private FireMode fireMode = FireMode.Single;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 0.1f;
        private float fireCooldown;
        [SerializeField] private WeaponRecoil weaponRecoil;


        private IWeapon currentWeapon;

        private void Awake()
        {
            if (currentWeaponComponent != null)
                currentWeapon = currentWeaponComponent as IWeapon;
        }

        private void Update()
        {
            if (currentWeapon == null) return;
            fireCooldown -= Time.deltaTime;

            if (Input.GetMouseButton(0) && fireCooldown <= 0f)
            {
                Shoot();
                fireCooldown = fireRate;
                currentWeapon.TriggerDown();
            }
            bool isADS = Input.GetMouseButton(1);
            bool isMoving = Input.GetKey(KeyCode.W);

            if (Input.GetKey(KeyCode.LeftShift))
            {
                weaponRecoil.SetState("Run");
            }
            else if (isMoving)
            {
                if (isADS)
                    weaponRecoil.SetState("Walk ADS");
                else
                    weaponRecoil.SetState("Walk");
            }
            else
            {
                if (isADS)
                    weaponRecoil.SetState("Idle ADS");
                else
                    weaponRecoil.SetState("Idle");
            }
        }
        void Shoot()
        {
            if (bulletPrefab == null)
            {
                Debug.LogWarning("BulletPrefab chưa được gán hoặc đã bị hủy!");
                return;
            }
            if (firePoint == null)
            {
                Debug.LogWarning("FirePoint chưa được gán hoặc đã bị hủy!");
                return;
            }
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0f;

            Vector2 dir = (mouseWorldPos - firePoint.position).normalized;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

            bullet.GetComponent<Bullet>().SetDirection(dir);
        }

    }
}




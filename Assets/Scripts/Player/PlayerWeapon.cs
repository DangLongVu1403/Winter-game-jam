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
        [SerializeField] private GameObject weapon;
        private float fireCooldown;
        [SerializeField] private WeaponRecoil weaponRecoil;
        [SerializeField] private GunController gunController;


        private IWeapon currentWeapon;

        private void Awake()
        {
            if (gunController == null)
                gunController = GetComponent<GunController>() ?? GetComponentInParent<GunController>();

            if (gunController == null)
            {
                Debug.LogError("WeaponRecoil: gunController null");
                enabled = false;
                return;
            }
            if (currentWeaponComponent != null)
                currentWeapon = currentWeaponComponent as IWeapon;
        }

        private void Update()
        {
            if (currentWeapon == null) return;
            fireCooldown -= Time.deltaTime;
            bool isADS = Input.GetMouseButton(1);
            bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

            if (Input.GetKey(KeyCode.LeftShift))
            {
                weaponRecoil.SetState("Run");
                weapon.transform.localPosition = Vector3.Lerp(weapon.transform.localPosition, new Vector3(0, 0, 0), Time.deltaTime * 15f);
            }
            else if (isMoving)
            {
                if (isADS)
                    weaponRecoil.SetState("Walk ADS");
                else
                    weaponRecoil.SetState("Walk");
                weapon.transform.localPosition = Vector3.Lerp(weapon.transform.localPosition, new Vector3(0, 0, 0), Time.deltaTime * 15f);
            }
            else
            {
                if (isADS)
                {
                    Debug.Log("ADS");
                    weaponRecoil.SetState("Idle ADS");
                }
                else
                    weaponRecoil.SetState("Idle");
                weapon.transform.localPosition = Vector3.Lerp(weapon.transform.localPosition, new Vector3(0.2f, 0, 0), Time.deltaTime * 15f);
            }
            if (Input.GetMouseButton(0) && fireCooldown <= 0f)
            {
                if (gunController.useBullet())
                {
                    Shoot();
                    fireCooldown = fireRate;
                    currentWeapon.TriggerDown();
                }
                else
                {
                }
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
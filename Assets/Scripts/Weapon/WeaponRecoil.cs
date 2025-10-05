using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponRecoil : MonoBehaviour
{
    [Header("Config")]
    public WeaponConfigSO config;

    [Header("References")]
    public Transform firePoint;
    public Camera playerCamera;
    public Transform weaponModel;

    [Header("State")]
    public string startStateName = "Idle";

    private RecoilState currentState;
    private float currentSpread;
    private float fireCooldown = 0f;
    private bool isFiring = false;

    private Vector2 currentCamRecoil = Vector2.zero;
    private Vector2 camRecoilVelocity = Vector2.zero;

    private Vector3 weaponOriginalLocalPos;
    private Vector3 weaponTargetLocalPos = Vector3.zero;
    private Vector3 weaponVelocity = Vector3.zero;

    private int patternIndex = 0;

    private Quaternion cameraOriginalLocalRot;
    [SerializeField] private GunController gunController;

    // ✅ flag chống bắn nhiều viên khi chỉ nhấn 1 lần
    private bool firedThisClick = false;

    void Start()
    {
        if (gunController == null)
            gunController = GetComponent<GunController>() ?? GetComponentInParent<GunController>();

        if (gunController == null)
        {
            Debug.LogError("WeaponRecoil: gunController null");
            enabled = false;
            return;
        }
        if (config == null) { Debug.LogError("WeaponRecoil: config null"); enabled = false; return; }
        if (playerCamera == null) { Debug.LogError("WeaponRecoil: playerCamera null"); enabled = false; return; }
        if (weaponModel == null) Debug.LogWarning("WeaponRecoil: weaponModel is null (kickback disabled)");

        cameraOriginalLocalRot = playerCamera.transform.localRotation;
        if (weaponModel != null) weaponOriginalLocalPos = weaponModel.localPosition;

        SetState(startStateName);
        currentSpread = currentState.baseSpreadAngle;
    }

    void LateUpdate()
    {
        bool wantFire = false;

        if (config.fireMode == WeaponConfigSO.WeaponFireMode.Automatic)
        {
            // giữ chuột để bắn liên tục
            wantFire = Input.GetButton("Fire1");
        }
        else
        {
            // nhấn chuột chỉ bắn 1 viên
            wantFire = Input.GetButton("Fire1");
        }

        fireCooldown -= Time.deltaTime;

        if (wantFire && fireCooldown <= 0f)
        {
            if (config.fireMode == WeaponConfigSO.WeaponFireMode.Automatic || !firedThisClick)
            {
                if (gunController.useBullet())
                {
                    Shoot();
                    isFiring = true;
                    firedThisClick = true; 
                }
                else
                {
                    gunController.loadBullet();
                }
            }
        }
        else if (!wantFire)
        {
            isFiring = false;
            firedThisClick = false; // reset khi nhả chuột
        }

        // Xử lý recoil decay
        float decayTime = isFiring ? currentState.recoilTriggerDownDecayTime : currentState.recoilTriggerUpDecayTime;
        float decayRate = decayTime > 0f ? (1f / decayTime) : 999f;
        currentSpread = Mathf.MoveTowards(currentSpread, currentState.baseSpreadAngle, decayRate * Time.deltaTime);

        float smoothTime = Mathf.Max(0.0001f, 1f / config.recoilReturnSpeed);
        currentCamRecoil = Vector2.SmoothDamp(currentCamRecoil, Vector2.zero, ref camRecoilVelocity, smoothTime);
        playerCamera.transform.localRotation = cameraOriginalLocalRot * Quaternion.Euler(currentCamRecoil.x, currentCamRecoil.y, 0f);

        if (weaponModel != null)
        {
            weaponTargetLocalPos = Vector3.SmoothDamp(
                weaponModel.localPosition,
                weaponTargetLocalPos,
                ref weaponVelocity,
                Mathf.Max(0.0001f, 1f / config.weaponKickReturnSpeed));

            weaponModel.localPosition = Vector3.SmoothDamp(
                weaponModel.localPosition,
                weaponTargetLocalPos == Vector3.zero ? weaponOriginalLocalPos : weaponTargetLocalPos,
                ref weaponVelocity,
                Mathf.Max(0.0001f, 1f / config.weaponKickReturnSpeed));
        }
    }

    void Shoot()
    {
        fireCooldown = 0.5f;

        Vector3 shootDir = playerCamera.transform.forward;

        float yaw = Random.Range(-currentSpread, currentSpread);
        float pitch = Random.Range(-currentSpread, currentSpread);
        Quaternion spreadRot = Quaternion.Euler(-pitch, yaw, 0f);

        shootDir = spreadRot * shootDir;

        if (Physics.Raycast(playerCamera.transform.position, shootDir, out RaycastHit hit, config.bulletRange, config.hitMask))
        {
            Debug.Log("Hit: " + hit.collider.name);
        }

        currentSpread += currentState.recoilIncreaseRate;
        currentSpread = Mathf.Clamp(currentSpread, 0f, 180f);

        if (config.useRecoilPattern && config.recoilPattern.Count > 0)
        {
            Vector2 p = config.recoilPattern[patternIndex % config.recoilPattern.Count];
            patternIndex++;
            currentCamRecoil += new Vector2(-p.x * config.recoilForce, p.y * config.recoilForce);
        }
        else
        {
            float vert = Random.Range(config.recoilForce * 0.8f, config.recoilForce * 1.2f);
            float horiz = Random.Range(-config.recoilForce, config.recoilForce) * 0.7f;
            currentCamRecoil += new Vector2(-vert, horiz);
        }

        if (weaponModel != null)
        {
            weaponTargetLocalPos = weaponOriginalLocalPos - weaponModel.localRotation * Vector3.forward * config.weaponKickback;
        }
    }

    public void SetState(string stateName)
    {
        foreach (var s in config.recoilStates)
        {
            if (s.stateName == stateName)
            {
                currentState = s;
                currentSpread = Mathf.Max(0f, s.baseSpreadAngle);
                return;
            }
        }

        if (config.recoilStates.Count > 0) currentState = config.recoilStates[0];
    }
}

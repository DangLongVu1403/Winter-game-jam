using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GunController : MonoBehaviour
{
    [SerializeField] private float offset = 92f;
    [SerializeField] private int bulletPistol = 30;
    [SerializeField] private int bulletShortgun = 8;
    [SerializeField] private int bulletRifle = 20;
    [SerializeField] private Sprite pistol;
    [SerializeField] private Sprite shortgun;
    [SerializeField] private Sprite rifle;
    [SerializeField] private Image mainImage;
    [SerializeField] private Image extraImage;
    [SerializeField] private Transform extraWeapon;
    [SerializeField] private TextMeshProUGUI mainBullet;
    [SerializeField] private TextMeshProUGUI extraBullet;
    [SerializeField] private TextMeshProUGUI hasBullet;
    [SerializeField] private int bulletPistolSum;
    [SerializeField] private int bulletShortgunSum;
    [SerializeField] private int bulletRifleSum;
    [SerializeField] private int mainBulletCount;
    [SerializeField] private int[] myWeapon = new int[2];
    [SerializeField] private int weaponSelected;

    [SerializeField] private GameObject bullet;
    [SerializeField] private TextMeshProUGUI bulletSum;

    private int gunType = 0;


    [Header("Panel unselect gun")]
    public GameObject unselectGun;
    public Image gun1;
    public Image gun2;


    void Start()
    {
        bulletPistolSum = 0;
        bulletRifleSum = 0;
        bulletShortgunSum = 0;
        setActivePanel(0);
        mainImage.sprite = pistol;
        extraWeapon.gameObject.SetActive(false);
        weaponSelected = 0;
        myWeapon[0] = 0;
        myWeapon[1] = -1;
        mainBulletCount = bulletPistol;
        bullet.SetActive(false);
    }

    void Update()
    {
        if(bulletPistolSum > 0)
        {
            bulletSum.text = bulletPistolSum.ToString();
            bullet.SetActive(true);
        }
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = mousePosition - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + offset;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        //weapon
        showWeaponManager(myWeapon, weaponSelected);
        if (myWeapon[0] != -1 || myWeapon[1] != -1)
        {
            setSpriteGun();
        }    
    }

    void  showRifle(Image image)
    {
        image.transform.rotation = Quaternion.Euler(0,0,-45);
    }

    void showNomal(Image image)
    {
        image.transform.rotation = Quaternion.identity;
    }

    void showWeaponManager(int[] weapon, int weaponSelected)
    {
        for (int i = 0; i < 2; i++)
        {
            if (weapon[i] == weaponSelected)
            {
                if (weaponSelected == 2)
                {
                    mainImage.sprite = GetWeaponSprite(weapon[i]);
                    showRifle(mainImage);
                    hasBullet.text = mainBulletCount.ToString();
                    mainBullet.text = bulletRifle.ToString();
                }
                else
                {
                    if (weaponSelected == 0)
                    {
                        hasBullet.text = mainBulletCount.ToString();
                        mainBullet.text = bulletPistol.ToString();
                    }
                    else if (weaponSelected == 1)
                    {
                        hasBullet.text = mainBulletCount.ToString();
                        mainBullet.text = bulletShortgun.ToString();
                    }
                    mainImage.sprite = GetWeaponSprite(weapon[i]);
                    showNomal(mainImage);
                }
            }
            else
            {
                if (weapon[i] == -1)
                {
                    extraWeapon.gameObject.SetActive(false);
                }
                else
                {
                    extraWeapon.gameObject.SetActive(true);
                    if (weapon[i] == 2)
                    {
                        extraImage.sprite = GetWeaponSprite(weapon[i]);
                        showRifle(extraImage);
                        extraBullet.text = bulletRifle.ToString();
                    }
                    else
                    {
                        extraImage.sprite = GetWeaponSprite(weapon[i]);
                        showNomal(extraImage);
                        if (weaponSelected == 0)
                        {
                            extraBullet.text = bulletPistol.ToString();
                        }
                        else if (weaponSelected == 1)
                        {
                            extraBullet.text = bulletShortgun.ToString();
                        }
                    }
                }
            }
        }
    }

    Sprite GetWeaponSprite(int id)
    {
        switch (id)
        {
            case 0: return pistol;
            case 1: return shortgun;
            case 2: return rifle;
            default: return null;
        }
    }

    public void pickUpBullet(int id, int amount)
    {
        switch (id)
        {
            case 0:
                bulletPistolSum += amount;
                break;
            case 1:
                bulletShortgunSum += amount;
                break;
            case 2:
                bulletRifleSum += amount;
                break;
        }
    }

    public bool useBullet()
    {
        mainBulletCount--;
        hasBullet.text = mainBulletCount.ToString();
        if (mainBulletCount < 0)
        {
            mainBulletCount = 0;
            hasBullet.text = mainBulletCount.ToString();
            return false;
        }
        return true;
    }

    public bool loadBullet()
    {
        switch (weaponSelected)
        {
            case 0:
                if (bulletPistolSum > 0 && mainBulletCount < bulletPistol)
                {
                    int need = bulletPistol - mainBulletCount;
                    if (bulletPistolSum >= need)
                    {
                        mainBulletCount += need;
                        bulletPistolSum -= need;
                    }
                    else
                    {
                        mainBulletCount += bulletPistolSum;
                        bulletPistolSum = 0;
                    }
                    hasBullet.text = mainBulletCount.ToString();
                    return true;
                }
                return false;
            case 1:
                if (bulletShortgunSum > 0 && mainBulletCount < bulletShortgun)
                {
                    int need = bulletShortgun - mainBulletCount;
                    if (bulletShortgunSum >= need)
                    {
                        mainBulletCount += need;
                        bulletShortgunSum -= need;
                    }
                    else
                    {
                        mainBulletCount += bulletShortgunSum;
                        bulletShortgunSum = 0;
                    }
                    hasBullet.text = mainBulletCount.ToString();
                    return true;
                }
                return false;
            case 2:
                if (bulletRifleSum > 0 && mainBulletCount < bulletRifle)
                {
                    int need = bulletRifle - mainBulletCount;
                    if (bulletRifleSum >= need)
                    {
                        mainBulletCount += need;
                        bulletRifleSum -= need;
                    }
                    else
                    {
                        mainBulletCount += bulletRifleSum;
                        bulletRifleSum = 0;
                    }
                    hasBullet.text = mainBulletCount.ToString();
                    return true;
                }
                return false;
            default: 
                return false;
        }
    }

    public void pickUpWeapon()
    {

        if (myWeapon[0] == -1)
        {
            if((myWeapon[1] != gunType))
                myWeapon[0] = gunType;
        } else if(myWeapon[1] ==-1) 
        {
            if ((myWeapon[0] != gunType))
                myWeapon[1] = gunType;
        } else
        {
            setActivePanel(1);
            Time.timeScale = 0f;
        }
    }

    public void pickUpWeaponButton(int position)
    {
        if (myWeapon[1] != -1 && myWeapon[0] != -1)  
        {
            myWeapon[position] = gunType;
            Time.timeScale = 1f;
            setActivePanel(0);
        }
    }

    public void swapWeapon()
    {
        if (weaponSelected == myWeapon[0])
        {
            weaponSelected = myWeapon[1];
        }
        else
        {
            weaponSelected = myWeapon[0];
        }
    } 

    void setSpriteGun()
    {
        gun1.sprite = GetWeaponSprite(myWeapon[0]);
        gun2.sprite = GetWeaponSprite(myWeapon[1]);
    }    

    public void setActivePanel(int id)
    {
        if (id == 0)
        {
            unselectGun.SetActive(false);
        } else
        {
            unselectGun.SetActive(true);
        }    
    }

    //receive event
    private void OnEnable()
    {
        Gun.OnGunPickup += HandleGunPickup;
    }

    private void OnDisable()
    {
        Gun.OnGunPickup -= HandleGunPickup;
    }

    void HandleGunPickup(int type)
    {
        gunType = type;
    }
}

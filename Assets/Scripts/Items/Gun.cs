using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Gun : MonoBehaviour
{
    [SerializeField] float duration = 5.0f;
    public GameObject player;
    [Header("UI chữ space khi nhặt đồ")]
    public GameObject interactUI;
    public int gun;
    public static event Action<int> OnGunPickup;

    // Start is called before the first frame update
    private IEnumerator Start()
    {
        // Chờ Player xuất hiện trong scene
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null; // đợi 1 frame
        }
        interactUI.SetActive(false);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            string spriteName = sr.sprite.name;
            switch (spriteName)
            {
                case "gun":
                    gun = 0;
                    break;
                case "rifle":
                    gun = 1;
                    break;
                case "submachine":
                    gun = 2;
                    break;
                default:
                    gun = 0;
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        float dist = Vector3.Distance(player.transform.position, transform.position);
        if (dist <= duration)
        {
            interactUI.SetActive(true);
            interactUI.transform.position = transform.position;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Destroy(gameObject);
                interactUI.SetActive(false);
                OnGunPickup?.Invoke(gun);
                GunController gunController = player.GetComponentInChildren<GunController>();
                gunController.pickUpWeapon();
                Debug.Log("nhặt rồi");
              
            }
        }
        else
        {
            interactUI.SetActive(false);
        }
        
    }  
}

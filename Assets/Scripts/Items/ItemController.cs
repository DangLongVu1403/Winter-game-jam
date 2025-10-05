using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    [Header("Prefab có SpriteRenderer")]
    public GameObject spritePrefab;

    [Header("Danh sách Sprite muốn spawn")]
    public List<Sprite> spriteList;

    [Header("Player để tính khoảng cách spawn")]
    public Transform player;

    [Header("xe")]
    public Transform car;

    [Header("Khoảng cách từ player")]
    public float spawnDistance = 30f;

    [Header("Target")]
    public Camera cam;            
    public RectTransform arrowUI;  

    [SerializeField] private float edgeOffset = 50f; // khoảng cách từ mép màn hình

    [Header("UI chữ E khi nhặt đồ")]
    public GameObject interactUI;

    private GameObject currentItem;

    private bool isItemActive = false;
    private bool hasItem = false;
    private float interactDistance = 5f;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!isItemActive && spriteList.Count > 0)
        {
            SpawnRandomSprite();
            isItemActive = true;
        }
        if (isItemActive && !hasItem)
        {
            float dist = Vector3.Distance(player.position, currentItem.transform.position);

            if (dist <= interactDistance)
            {
                interactUI.SetActive(true);
                interactUI.transform.position = currentItem.transform.position;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    hasItem = true;
                    interactUI.SetActive(false);
                    Destroy(currentItem);
                }
            }
            else
            {
                interactUI.SetActive(false);
            }
        }
        if (hasItem)
        {
            float distToCar = Vector3.Distance(car.position, player.position);
            if (distToCar <= interactDistance)
            {
                interactUI.SetActive(true);
                interactUI.transform.position = car.transform.position;
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hasItem = false;
                    isItemActive = false;
                    interactUI.SetActive(false);
                }
            }
            else
            {
                interactUI.SetActive(false);
            }
        }
        if (  isItemActive && !hasItem )
        {
            TargetItem(currentItem.transform, cam, arrowUI, edgeOffset);
        }
    }

    public void SpawnRandomSprite()
    {
        if (spritePrefab == null || spriteList == null || spriteList.Count == 0 || player == null)
        {
            Debug.LogWarning("Thiếu prefab, danh sách sprite hoặc player!");
            return;
        }

        int randIndex = Random.Range(0, spriteList.Count);
        Sprite spriteToSpawn = spriteList[randIndex];

        spriteList.RemoveAt(randIndex);

        Vector2 randomDir = Random.insideUnitCircle.normalized;

        Vector3 spawnPos = player.position + (Vector3)(randomDir * spawnDistance);

        GameObject obj = Instantiate(spritePrefab, spawnPos, Quaternion.identity);
        currentItem = obj;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = spriteToSpawn;
        }

    }

    void TargetItem(Transform target, Camera cam, RectTransform arrowUI, float edgeOffset)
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

    public bool Winner()
    {
        return spriteList.Count == 0 && !isItemActive && !hasItem;
    }

}

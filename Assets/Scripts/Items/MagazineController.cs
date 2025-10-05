using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagazineController : MonoBehaviour
{
    [SerializeField] private float distance = 5f;
    private GameObject player = null;
    // Start is called before the first frame update
    private IEnumerator Start()
    {
        // Chờ Player xuất hiện trong scene
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null; // đợi 1 frame
        }
    }

    // Update is called once per frame
    void Update()
    {
        //if (player != null)
        //{
        //    Debug.Log("player");
        //}
        
        if (Vector3.Distance(transform.position, player.transform.position) < distance)
        {
            Destroy(gameObject);
            player.GetComponentInChildren<GunController>().pickUpBullet(0,20);
        }
    }
}

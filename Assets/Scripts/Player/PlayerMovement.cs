using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerMovement : MonoBehaviour {
    [SerializeField] private float speed = 2.5f; 
    public Vector3 movement;
    private PlayerController playerController;
    void Awake() 
    { 
        playerController = GetComponent<PlayerController>();
    } 
    void Update() 
    { 
        float horizontalInput = Input.GetAxis("Horizontal"); 
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 inputDir = new Vector3(horizontalInput, verticalInput, 0);

        // Kiểm tra nếu đang giữ Shift (trái hoặc phải)
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            
            if (inputDir.magnitude > 0)
            { 
                playerController.EnduranceConsumption();
                speed = 15f;
            }
            if (playerController.endurance <= 0)
            {
                speed = 5f;
            }
        } 
        else if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            if (inputDir.magnitude > 0)
            {
                playerController.EnduranceConsumption();
                speed = 15f;
            }
            if (playerController.endurance <= 0)
            {
                speed = 5f;
            }
        }
        if (inputDir.magnitude == 0)
        {
            speed = 5f;
            playerController.EnduranceRecovery();
        }
        movement = inputDir * speed * Time.deltaTime; 
        transform.Translate(movement, Space.World); 
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); 



        Vector3 lookDir = mousePos - transform.position; 
        lookDir.z = 0f; float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f); 
    } 

}
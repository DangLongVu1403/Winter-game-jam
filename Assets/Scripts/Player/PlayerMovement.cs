using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerMovement : MonoBehaviour {
    [SerializeField] private float speed = 5f; 
    public Vector3 movement;
    void Start() 
    { 
    
    } 
    void Update() 
    { 
        float horizontalInput = Input.GetAxis("Horizontal"); 
        float verticalInput = Input.GetAxis("Vertical"); 
        movement = new Vector3(horizontalInput, verticalInput, 0) * speed * Time.deltaTime; 
        transform.Translate(movement, Space.World); 
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); 

        Vector3 lookDir = mousePos - transform.position; 
        lookDir.z = 0f; float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f); 
    } 
}
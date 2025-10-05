using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float health = 100f;
    public float endurance = 100f;
    [SerializeField] private Slider sliderHealth;
    [SerializeField] private Slider sliderEndurance;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject escaped;
    private ItemController itemController;

    // Start is called before the first frame update
    void Start()
    {
        gameOver.SetActive(false);
        escaped.SetActive(false);
        itemController = FindObjectOfType<ItemController>();
    }

    // Find an ItemController instance in the scene and call Winner() on it
    void Update()
    {
        sliderHealth.value = health / 100f;
        sliderEndurance.value = endurance / 100f;
        bool isWinner = itemController != null && itemController.Winner();
        if (isWinner)
        {
            escaped.SetActive(true);
            Time.timeScale = 0f;
        }else if (itemController == null)
        {
            Debug.Log("ItemController not found returned false.");
        }    
    }

    public void Takedamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        gameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    public void EnduranceConsumption()
    {
        endurance -= 10* Time.deltaTime;
        if (endurance < 0f) endurance = 0f;
    }

    public void EnduranceRecovery()
    {
        endurance += 1f * Time.deltaTime;
        if (endurance > 100f) endurance = 100f;
    }


}

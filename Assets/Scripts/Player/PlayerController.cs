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

    // Start is called before the first frame update
    void Start()
    {
        gameOver.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        sliderHealth.value = health/100f;
        sliderEndurance.value = endurance/100f;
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

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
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

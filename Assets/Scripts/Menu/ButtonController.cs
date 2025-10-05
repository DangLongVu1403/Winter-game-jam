using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private GameObject settings;
    // Start is called before the first frame update
    void Start()
    {
        settings.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CloseSettings()
    {
        settings.SetActive(false);
    }
    public void OpenSettings()
    {
        settings.SetActive(true);
    }
    public void LoadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}

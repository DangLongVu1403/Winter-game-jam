using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private GameObject player;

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

    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Credit()
    {

    }
    public void swapWeapon()
    {
        GunController gunController = player.GetComponentInChildren<GunController>();
        gunController.swapWeapon();
    }
}

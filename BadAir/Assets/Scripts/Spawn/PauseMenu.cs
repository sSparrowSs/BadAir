using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private bool PauseGame;
    public GameObject pauseGameMenu;
    public GameObject panel;
    private bool DieScreen;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (PauseGame)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseGameMenu.SetActive(false);
        Time.timeScale = 1f;
        PauseGame = false;
    }

    public void Pause()
    {
        pauseGameMenu.SetActive(true);
        Time.timeScale = 0f;
        PauseGame = true;
    }
    public void LoadMenu()
    {
        Time.timeScale= 1f;
        SceneManager.LoadScene("Menu");
        EnemyCount.enemys = 0;
    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
        EnemyCount.enemys = 0;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Enemy")
        {
            panel.SetActive(true);
            Time.timeScale = 0;
            PauseGame = true;
            Destroy(gameObject);
        }        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameObject.Find("DeleteEnemy") == null)
        {
            panel.SetActive(true);
            Time.timeScale = 0;
            PauseGame = true;
            Destroy(gameObject);
        }
        if (HealthSystem.health == 0)
        {
            panel.SetActive(true);
            Time.timeScale = 0;
            PauseGame = true;
            Destroy(gameObject);
        }
    }
}

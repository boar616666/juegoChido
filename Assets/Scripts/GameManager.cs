using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public Button menuButton;
    public GameObject gameOverPanel;

    private bool gameOverActivo = false;
    private bool mostrandoGameOver = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(ReiniciarEscena);

        if (menuButton != null)
            menuButton.onClick.AddListener(IrAlMenu);
    }

    void Update()
    {
        // Solo permite reiniciar con R cuando el Game Over está activo
        if (gameOverActivo && Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarEscena();
        }
        
        // QUITAMOS el Input.GetKeyDown(KeyCode.Escape) para el menú
        // Ya que lo usas para pausar en otro script
        
        // Mantenemos M para ir al menú si quieres
        if (Input.GetKeyDown(KeyCode.M))
        {
            IrAlMenu();
        }
    }

    public void GameOver()
    {
        if (mostrandoGameOver) return;
        
        mostrandoGameOver = true;
        gameOverActivo = true;
        
        StartCoroutine(MostrarGameOverConDelay(0.5f));
    }

    private IEnumerator MostrarGameOverConDelay(float delaySegundos)
    {
        yield return new WaitForSeconds(delaySegundos);
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = "Game Over!";
    }

    public void GameOverConDelay(float delayPersonalizado)
    {
        if (mostrandoGameOver) return;
        
        mostrandoGameOver = true;
        gameOverActivo = true;
        
        StartCoroutine(MostrarGameOverConDelay(delayPersonalizado));
    }

    public void ReiniciarEscena()
    {
        Time.timeScale = 1f;
        mostrandoGameOver = false;
        gameOverActivo = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        mostrandoGameOver = false;
        gameOverActivo = false;
        SceneManager.LoadScene("MainMenu");
    }
}
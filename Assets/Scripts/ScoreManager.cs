using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    private int score = 0;

    [Header("Puntaje")]
    public TextMeshProUGUI scoreText;

    [Header("Pausa")]
    public GameObject menuPausa;      // Asigna tu Panel aquí (por ejemplo: Panel)
    public GameObject botonPausa;     // Asigna el botón de pausa (por ejemplo: Button)
    public GameObject botonReanudar;  // Asigna el botón "Reanudar" (opcional si lo tienes separado)

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Time.timeScale = 1f; // Asegura que el juego no inicie en pausa
    }

    void Start()
    {
        if (menuPausa != null)
            menuPausa.SetActive(false);  // Oculta el panel al iniciar
    }

    void Update()
    {
        // Solo muestra el tiempo si no está pausado
        if (Time.timeScale != 0f)
        {
            scoreText.text = score.ToString(); // Actualiza el texto en tiempo real
        }
    }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void PausarJuego()
    {
        Time.timeScale = 0f;
        menuPausa.SetActive(true);
        botonPausa.SetActive(false);
    }

    public void ReanudarJuego()
    {
        Time.timeScale = 1f;
        menuPausa.SetActive(false);
        botonPausa.SetActive(true);
    }
}

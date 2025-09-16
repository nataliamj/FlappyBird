using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class Star : MonoBehaviour
{
    public int points = 5; // Puntos que da esta estrella

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Asegúrate de que el Bird tenga el tag "Player"
        {
            ScoreManager.Instance.AddPoints(points);
            gameObject.SetActive(false);
        }
    }
}


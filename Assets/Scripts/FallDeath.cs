using UnityEngine;
using UnityEngine.SceneManagement;

public class FallDeath : MonoBehaviour
{
    public float deathY = -10f; // уровень, ниже которого персонаж умирает

    void Update()
    {
        if (transform.position.y < deathY)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player died from falling!");

        // Перезагрузка сцены
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Или можно просто отключить объект:
        // gameObject.SetActive(false);
    }
}
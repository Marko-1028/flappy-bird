using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int Score = 0;
    [SerializeField] TextMeshProUGUI log;
    public GameObject deathScreen;
    public bool hasDied = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Score += 1;
            Destroy(collision.gameObject);

            if (log != null)
            {
                log.text = " " + Score;
            }
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            hasDied = true;
            deathScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Flappy Bird game");
    }
}
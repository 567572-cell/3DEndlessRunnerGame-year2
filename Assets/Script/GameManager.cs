using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Keeps the score and banana count, and shows the Game Over screen.
// The UI is made in the Hierarchy - this script only changes the words and shows/hides the panel.
public class GameManager : MonoBehaviour
{
    public Transform player;

    public TMP_Text scoreText;
    public TMP_Text bananaText;

    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public GameObject pausePanel;

    public AudioSource music;
    public AudioSource gameOverSound;

    int bananas = 0;
    int score = 0;
    float startZ;
    bool isGameOver = false;

    void Start()
    {
        startZ = player.position.z;
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        // score = how far you've run + 10 for every banana
        score = (int)(player.position.z - startZ) + bananas * 10;
        scoreText.text = "Score: " + score;
    }

    public void AddBanana()
    {
        bananas = bananas + 1;
        bananaText.text = "Bananas: " + bananas;
    }

    public void GameOver()
    {
        isGameOver = true;

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        finalScoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + highScore;
        Invoke("ShowGameOver", 1f);   // wait 1 second so you can see the player fall over
    }

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        if (music != null) music.Stop();
        if (gameOverSound != null) gameOverSound.Play();
    }

    // These are linked to the buttons in the Inspector (On Click)
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartPauseMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }
}

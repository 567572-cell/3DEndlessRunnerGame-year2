using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Put this on the MainMenu object in the MainMenu scene.
// The Play and Quit buttons are linked to these in the Inspector (On Click).
public class MainMenu : MonoBehaviour
{
    public TMP_Text highScoreText;

    void Start()
    {
        highScoreText.text = "High Score: " + PlayerPrefs.GetInt("HighScore", 0);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Debug.Log("Quit (only works in a built game)");
        Application.Quit();
    }
}

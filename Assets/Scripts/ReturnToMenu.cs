
using UnityEngine;
using UnityEngine.SceneManagement;

// Developed with AI assistance - ChatGPT.
// Allows the player to return to the main menu.

public class ReturnToMenu : MonoBehaviour
{
    public void GoToMainMenu()
    {
        // Restore normal game time.
        Time.timeScale = 1f;

        // Load the main menu scene.
        SceneManager.LoadScene("MainMenu");
    }
}


using UnityEngine;
using UnityEngine.SceneManagement;

// Developed with AI assistance - ChatGPT.
// Manages the main menu and instructions panel.

public class MainMenuManager : MonoBehaviour
{
    public GameObject howToPlayPanel;

    private void Start()
    {
        // Hide the instructions when the menu starts.
        CloseInstructions();
    }

    public void PlayGame()
    {
        // Load the Emerald Swamp level.
        Time.timeScale = 1f;
        SceneManager.LoadScene("SwampLevel");
    }

    public void OpenInstructions()
    {
        // Display the instructions panel.
        howToPlayPanel.SetActive(true);
    }

    public void CloseInstructions()
    {
        // Return to the main menu.
        howToPlayPanel.SetActive(false);
    }

    public void ExitGame()
    {
        // Close the application.
        Application.Quit();
        Debug.Log("Game closed");
    }
}

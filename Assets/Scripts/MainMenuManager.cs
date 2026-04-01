using UnityEngine;
using UnityEngine.SceneManagement;

// The script filename should be "MainMenuManager.cs"
public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("Play Game button clicked!");

        // Play a UI click sound before loading the scene
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound("Click");
        }

        // Make sure the name "SampleScene" matches your main game scene's filename exactly
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenOptions()
    {
        Debug.Log("Options button clicked!");

        // Play a UI click sound
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound("Click");
        }

        // Add any logic here to open an options panel in the future
    }

    public void OpenSkins()
    {
        Debug.Log("Skins button clicked!");
        
        // Play a UI click sound
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound("Click");
        }

        // Add any logic here to open a skins/shop panel in the future
    }

    // NEW METHOD: Handles quitting the game.
    public void QuitGame()
    {
        Debug.Log("Quit button pressed!");

        // Play a UI click sound
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound("Click");
        }
        Application.Quit();
    }
}
using UnityEngine;
using UnityEngine.SceneManagement; // Needed to load scenes

public class LevelManager : MonoBehaviour
{

    // It loads the next scene in the Build Settings list.
    public void LoadNextLevel()
    {
        // Get the index (number) of the scene that is currently active.
        // Example: If you're on scene 1, this returns 1.
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        // Load the next scene by adding 1 to the current scene index.
        // Example: If you're on scene 1, this loads scene 2.
        SceneManager.LoadScene(currentIndex + 1);
        //this is basically calling on a list
    }

    public void RestartLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(currentIndex);
        //basically reloads the scene
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene(0);
        //0 is the menu scene
    }
}

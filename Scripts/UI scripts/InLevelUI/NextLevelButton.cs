using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelButton : MonoBehaviour
{
    public GameObject nextLevelButton;

    void Start()
    {
        nextLevelButton.SetActive(FindNextSceneStartingWith("Level") != null);
    }

    string FindNextSceneStartingWith(string prefix)
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int total = SceneManager.sceneCountInBuildSettings;

        for (int i = currentIndex + 1; i < total; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);

            if (name.StartsWith(prefix))
                return name;
        }

        return null;
    }
}
//trhis script is completly AI
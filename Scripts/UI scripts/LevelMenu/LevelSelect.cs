using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelSelect : MonoBehaviour
{
    
    public void LevelChoice(int level)//the level should be the level + 1 for example level 1 should be 2
    {
        SceneManager.LoadScene(level);
    }
    
}

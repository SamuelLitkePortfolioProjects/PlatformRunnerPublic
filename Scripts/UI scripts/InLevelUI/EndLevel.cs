using System.Collections.Generic;
using UnityEngine;

public class EndLevel : MonoBehaviour
{
    public GameObject endMenu;
    public List<GameObject> inGameButtons = new List<GameObject>();
    
    public TimeScript timeScript;
    public void TriggerEndLevel()
    {
        StartCoroutine(EndGame());
        timeScript.StopTimer();
    }

    private System.Collections.IEnumerator EndGame()
    {
        yield return new WaitForSeconds(.7f); 
        yield return null;
        Time.timeScale = 0f;
        endMenu.SetActive(true);
        foreach(GameObject button in inGameButtons)
        {
            button.SetActive(false);
        }
       
    }
}

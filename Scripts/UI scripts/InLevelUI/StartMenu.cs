using UnityEngine;
using System.Collections.Generic;

public class StartMenu : MonoBehaviour
{
    public TimeScript timeScript;
    public GameObject startMenu;  
    public GameObject endMenu;
    public List <GameObject> inGameButtons = new List <GameObject>();
   
    void Start()
    {
        Time.timeScale = 0f; //this sets it to pause

        startMenu.SetActive(true); //SetActive makes it well active
        endMenu.SetActive(false);
        foreach(GameObject button in inGameButtons)
        {
            button.SetActive(false); 
        }
    }
   
    public void StartGame()
    {
        // Hide the button
        startMenu.SetActive(false);
        foreach(GameObject button in inGameButtons)
        {
            button.SetActive(true); 
        }

        timeScript.StartTimer();
        
        // Unpause the game
        Time.timeScale = 1f; //this starts the game

    }

    

}//it is important to note that some of the buttons that are SetActive.(false) on start are in there own scripts.



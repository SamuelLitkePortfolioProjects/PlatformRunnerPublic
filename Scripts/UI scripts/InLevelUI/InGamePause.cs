using UnityEngine;

public class InGamePause : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject inGameButtons;
    public GameObject playButton;
    
    public GameObject menuButton;
    private bool isPaused = false;
    public void Start()
    {
        playButton.SetActive(false);
        menuButton.SetActive(false);
    }
    public void Update()
    {
        if(inGameButtons.activeSelf || playButton.activeSelf) //this checks whether either is active needed to prevent the player from pausing before even starting the game
        {
            if(Input.GetKeyDown(KeyCode.P))
            {
                TogglePause();
            }
        }
    }
    public void TogglePause()
    {
        isPaused = !isPaused;
        if(isPaused){PauseButton();}
        else{PauseButton();} //this allows the player to toggle between paused and not paused
    }
    public void PauseButton()
    {
        Time.timeScale = 0f;
        inGameButtons.SetActive(false);
        playButton.SetActive(true);
        menuButton.SetActive(true);
    }

    public void PlayButton()
    {
        playButton.SetActive(false);
        menuButton.SetActive(false);
        inGameButtons.SetActive(true);
        Time.timeScale = 1f;
    }
}

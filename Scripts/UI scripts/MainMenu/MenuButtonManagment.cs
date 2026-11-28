
using UnityEngine;


public class MenuButtonManagment : MonoBehaviour
{
   public GameObject mainMenu;
   public GameObject levelMenu;
   public GameObject customizationMenu;

    public GameObject howToPlayButton;

    public GameObject backButton;
    public void Start()
    {
        ActivateMainMenu();
    }
    public void ActivateMainMenu()
    {
        mainMenu.SetActive(true);
        levelMenu.SetActive(false);
        customizationMenu.SetActive(false);
        howToPlayButton.SetActive(false);
        backButton.SetActive(false);
    }

    public void PlayButton()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(true);
        customizationMenu.SetActive(false);
        howToPlayButton.SetActive(false);
        backButton.SetActive(true);
    }

    public void CharacterButton()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(false);
        customizationMenu.SetActive(true);
        howToPlayButton.SetActive(false);
        backButton.SetActive(true);
    }

    public void HowToPlayButton()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(false);
        customizationMenu.SetActive(false);
        howToPlayButton.SetActive(true);
        backButton.SetActive(true);
    }

}

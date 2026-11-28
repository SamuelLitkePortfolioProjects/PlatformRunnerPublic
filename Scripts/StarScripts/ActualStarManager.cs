using UnityEngine;
using TMPro;

public class ActualStarManager : MonoBehaviour
{
    public static ActualStarManager Instance;
    void Awake()
    {
        Instance = this;
    }
 


    public TextMeshProUGUI starText;

    // This is the current number of stars the player has
    public int stars = 0;

    void Start()
    {
        // Load stars from the save file when the game starts
        stars = StarManager.LoadStars();
        UpdateUI();
    }

    // Call this whenever the player earns stars
    public void AddStars(int amount)
    {
        stars += amount; // Increase the star count
        StarManager.SaveStars(stars); // Save the new value
        UpdateUI();
    }

    public void SpendStars(int amount)
    {
        stars -= amount;
        StarManager.SaveStars(stars);
        UpdateUI();   // UI refresh happens here too
    }


    public void UpdateUI()
    {
        starText.text = "Stars: " + stars;
    }


    //later this will need to take away stars as well when something is bought
}


using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerData playerData;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load saved data
            playerData = SaveSystem.LoadPlayer();

            // If no save exists, create a new one
            if (playerData == null)
                playerData = new PlayerData(0);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

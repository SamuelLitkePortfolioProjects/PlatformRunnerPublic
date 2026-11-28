using UnityEngine;
using System.IO;

public class StarManager : MonoBehaviour
{
    [System.Serializable]
    public class StarData
    {
        public int stars;
    }

    

    
    // This is where the save file will be stored on the player's device
    private static string path = Application.persistentDataPath + "/stars.json";

    // This function SAVES the star count to a JSON file
    public static void SaveStars(int stars)
    {
        // Create a new StarData object to hold the value
        StarData data = new StarData();
        data.stars = stars;

        // Convert the StarData object into a JSON string
        string json = JsonUtility.ToJson(data, true);

        // Write the JSON string into a file on the computer
        File.WriteAllText(path, json);
    }

    // This function LOADS the star count from the JSON file
    public static int LoadStars()
    {
        // If the file doesn't exist yet, return 0 stars
        if (!File.Exists(path))
        {
            return 0;
        }

        // Read the JSON text from the file
        string json = File.ReadAllText(path);

        // Convert the JSON text back into a StarData object
        StarData data = JsonUtility.FromJson<StarData>(json);

        // Return the number of stars stored in the file
        return data.stars;
    }



    
}
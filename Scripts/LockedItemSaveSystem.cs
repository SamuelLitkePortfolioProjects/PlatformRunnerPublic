
    
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LockedItemSaveSystem : MonoBehaviour
{
    [System.Serializable]
    public class ItemData
    {
        public List<string> unlockedItems = new List<string>();
    }

    private static string path = Application.persistentDataPath + "/UnlockedItems.json";

    // SAVE
    public static void SaveUnlockedItems(List<string> items)
    {
        ItemData data = new ItemData();
        data.unlockedItems = items;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    // LOAD
    public static List<string> LoadUnlockedItems()
    {
        if (!File.Exists(path))
        {
            return new List<string>(); // return empty list
        }

        string json = File.ReadAllText(path);
        ItemData data = JsonUtility.FromJson<ItemData>(json);

        return data.unlockedItems;
    }
}

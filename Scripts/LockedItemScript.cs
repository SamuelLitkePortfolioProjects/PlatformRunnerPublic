using System.Collections.Generic;
using UnityEngine;

public class LockedItemScript : MonoBehaviour
{
    private List<string> unlockedItems;

    public string itemID;
    public GameObject lockedButton;
    public GameObject unlockedButton;
    public int costOfItem;

    void Start()
    {
        unlockedItems = LockedItemSaveSystem.LoadUnlockedItems();

        if (unlockedItems.Contains(itemID))
        {
            lockedButton.SetActive(false);
            unlockedButton.SetActive(true);
        }
        else
        {
            lockedButton.SetActive(true);
            unlockedButton.SetActive(false);
        }
    }

    public void UnlockItem()
    {
        if (unlockedItems.Contains(itemID))
            return;

        if (ActualStarManager.Instance.stars >= costOfItem)
        {
            ActualStarManager.Instance.SpendStars(costOfItem);
            unlockedItems.Add(itemID);
            LockedItemSaveSystem.SaveUnlockedItems(unlockedItems);

            lockedButton.SetActive(false);
            unlockedButton.SetActive(true);

            //Debug.Log(itemID + " unlocked!");
        }
        
    }
}

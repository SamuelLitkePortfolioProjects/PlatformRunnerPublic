
using System.Collections.Generic;
using UnityEngine;

public class HatEquip : MonoBehaviour
{
    public List<GameObject> AddOns = new List<GameObject>(); 
    public List<GameObject> CapeAddOns = new List<GameObject>();

    public void ActivateObject(int index)
    {
        foreach (GameObject item in AddOns)
            item.SetActive(false);

        AddOns[index].SetActive(true);

        // SAVE
        GameManager.Instance.playerData.hatIndex = index;
        SaveSystem.SavePlayer(GameManager.Instance.playerData);
    }

    public void ActivateCapeObject(int index)
    {
        // Disable all capes and their children
        foreach (GameObject item in CapeAddOns)
        {
            item.SetActive(false);

            foreach (var renderer in item.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = false;
        }

        // Enable selected cape and its children
        CapeAddOns[index].SetActive(true);

        foreach (var renderer in CapeAddOns[index].GetComponentsInChildren<Renderer>(true))
            renderer.enabled = true;

        // SAVE
        GameManager.Instance.playerData.capeIndex = index;
        SaveSystem.SavePlayer(GameManager.Instance.playerData);
    }


    public void LoadSavedCosmetics()
    {
        int hat = GameManager.Instance.playerData.hatIndex;
        int cape = GameManager.Instance.playerData.capeIndex;

        if (hat >= 0 && hat < AddOns.Count)
            ActivateObject(hat);

        if (cape >= 0 && cape < CapeAddOns.Count)
            ActivateCapeObject(cape);
    }
}
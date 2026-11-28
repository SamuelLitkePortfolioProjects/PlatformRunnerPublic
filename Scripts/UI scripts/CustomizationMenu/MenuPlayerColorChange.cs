using UnityEngine;

public class MenuPlayerColor : MonoBehaviour
{
    public Renderer playerRenderer;
    public Material[] colorMaterials;

    private int currentIndex = 0;

    private void Start()
    {
        // 1. Load saved color
        int index = GameManager.Instance.playerData.materialIndex;

        if (index < 0 || index >= colorMaterials.Length)
            index = 0;

        currentIndex = index;
        playerRenderer.material = colorMaterials[currentIndex];

        // 2. Load hats + capes
        HatEquip hatEquip = GetComponent<HatEquip>();
        if (hatEquip != null)
            hatEquip.LoadSavedCosmetics();
    }

    private void OnMouseDown()
    {
        currentIndex++;

        if (currentIndex >= colorMaterials.Length)
            currentIndex = 0;

        // Apply new material
        playerRenderer.material = colorMaterials[currentIndex];

        // Save to GameManager
        GameManager.Instance.playerData.materialIndex = currentIndex;

        // Save to disk
        SaveSystem.SavePlayer(GameManager.Instance.playerData);
    }
}

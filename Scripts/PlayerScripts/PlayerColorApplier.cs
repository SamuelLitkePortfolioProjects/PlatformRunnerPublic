using UnityEngine;

public class PlayerColorApplier : MonoBehaviour
{
    public Renderer playerRenderer;
    public Material[] colorMaterials;



    private void Start()
    {
        int index = GameManager.Instance.playerData.materialIndex;
        playerRenderer.material = colorMaterials[index];

        GetComponent<HatEquip>().LoadSavedCosmetics();
    }
}

using UnityEngine;
using System.Collections;
public class MainMenuPlayer : MonoBehaviour
{
    public Renderer playerRenderer;
    public Material[] colorMaterials;

    private void Start()
    {
        int index = GameManager.Instance.playerData.materialIndex;
        playerRenderer.material = colorMaterials[index];

        StartCoroutine(DelayedCosmeticLoad());
    }

    private IEnumerator DelayedCosmeticLoad()
    {
        yield return null; // wait one frame
        GetComponent<HatEquip>().LoadSavedCosmetics();
    }

}

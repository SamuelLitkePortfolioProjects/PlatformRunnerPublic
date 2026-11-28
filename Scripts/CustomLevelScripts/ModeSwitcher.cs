using UnityEngine;

public class ModeSwitcher : MonoBehaviour
{
    public BlockSaveSystem saveSystem;
    public GameObject endPlatform;

    public GameObject editorUI;
    public GameObject gameplayUI;
    public GameObject player;

    // -----------------------------
    // SWITCH TO PLAY MODE
    // -----------------------------
    public void PlayMode()
    {
        if (saveSystem.lastSpawned != null)
        {
            Vector3 pos = saveSystem.lastSpawned.transform.position;
            Quaternion rot = saveSystem.lastSpawned.transform.rotation;

            Destroy(saveSystem.lastSpawned);

            endPlatform.transform.position = pos;
            endPlatform.transform.rotation = rot;
            endPlatform.SetActive(true);
        }

        editorUI.SetActive(false);
        gameplayUI.SetActive(true);
        player.SetActive(true);
    }

    // -----------------------------
    // SWITCH TO EDIT MODE
    // -----------------------------
    public void EditMode()
    {
        endPlatform.SetActive(false);

        editorUI.SetActive(true);
        gameplayUI.SetActive(false);
        player.SetActive(false);
    }
}


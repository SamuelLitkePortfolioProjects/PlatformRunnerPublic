using UnityEngine;

public class ModeManager : MonoBehaviour
{
    public GameObject editMode;     // UI for edit mode
    public GameObject playMode;     // UI for play mode

    public GameObject levelEditor;  // Objects for edit mode
    public GameObject playLevel;    // Objects for play mode

    public GameObject endPlatform;  // End platform object (inactive by default)
    public PlatformSpawn placer;    // Script that stores lastSpawned

    void Start()
    {
        // Start in edit mode
        editMode.SetActive(true);
        playMode.SetActive(false);

        levelEditor.SetActive(true);
        playLevel.SetActive(false);

        endPlatform.SetActive(false); // Make sure it's hidden at start
    }

    public void PlayButton()
    {
        // --- Replace last placed block with end platform ---
        if (placer.lastSpawned != null)
        {
            Vector3 pos = placer.lastSpawned.transform.position;
            Quaternion rot = placer.lastSpawned.transform.rotation;

            Destroy(placer.lastSpawned);

            endPlatform.transform.position = pos;
            endPlatform.transform.rotation = rot;
            endPlatform.SetActive(true);
        }

        // --- Switch to play mode ---
        editMode.SetActive(false);
        playMode.SetActive(true);

        levelEditor.SetActive(false);
        playLevel.SetActive(true);
    }

    public void EditButton()
    {
        // Hide end platform
        endPlatform.SetActive(false);

        // --- Switch to edit mode ---
        editMode.SetActive(true);
        playMode.SetActive(false);

        levelEditor.SetActive(true);
        playLevel.SetActive(false);

        // Respawn platforms (your existing system)
        PlatformManager platformRespawn = FindFirstObjectByType<PlatformManager>();
        platformRespawn.ResetAllPlatforms();
    }
}

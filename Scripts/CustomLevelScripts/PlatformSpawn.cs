using UnityEngine;

public class PlatformSpawn : MonoBehaviour
{
    public Transform spawnPoint;

    // This will store the most recently spawned platform
    public GameObject lastSpawned;

    public GameObject platformTypeSelect;
    public GameObject platformPlaceUI;

    public void SpawnObject(GameObject prefab)
    {
        // Spawn the platform
        lastSpawned = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        
        platformTypeSelect.SetActive(false);
        platformPlaceUI.SetActive(true);
        
        
    }

    void Update()
    {
        PlatformMovement();
    }

    public void PlatformMovement()
    {
        if (lastSpawned == null)
            return; // No platform spawned yet

        Transform p = lastSpawned.transform;

        // Forward (W)
        if (Input.GetKeyDown(KeyCode.W))
            p.position += Vector3.forward * 2f;

        // Backward (S)
        if (Input.GetKeyDown(KeyCode.S))
            p.position += Vector3.back * 2f;

        // Left (A)
        if (Input.GetKeyDown(KeyCode.A))
            p.position += Vector3.left * 2f;

        // Right (D)
        if (Input.GetKeyDown(KeyCode.D))
            p.position += Vector3.right * 2f;

        // Up (E)
        if (Input.GetKeyDown(KeyCode.E))
            p.position += Vector3.up * 1f;

        // Down (Q)
        if (Input.GetKeyDown(KeyCode.Q) && lastSpawned.transform.position.y >= 0f)
            p.position += Vector3.down * 1f;
    }

    public void CancelButton()
    {
        Destroy(lastSpawned);
        platformTypeSelect.SetActive(true);
        platformPlaceUI.SetActive(false);
    }

    public void PlaceButton()
    {
        platformTypeSelect.SetActive(true);
        platformPlaceUI.SetActive(false);
        //This is here so that the spawn point moves only after you have placed the platform and only moves it 2 units right of that platform
        Vector3 pos = spawnPoint.transform.position;
        pos = lastSpawned.transform.position;
        pos.x = lastSpawned.transform.position.x + 2f;
        spawnPoint.transform.position = pos;
    }
}

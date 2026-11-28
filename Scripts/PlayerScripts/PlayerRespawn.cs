
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    
     public Transform SpawnPoint; 
    // This is where the player will respawn

    public float fallLimit = -5f;
    // If the player's Y position goes below this, they fall

    void Start()
    {
        Respawn();
    }

    // Update is called once per frame
    void Update()
    {
       // Check the player's vertical position every frame
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
 
    }

    void Respawn()
    {
        // Move the player back to the spawn point
        transform.position = SpawnPoint.position;

        // Optional: reset velocity if using Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
        PlatformManager platformRespawn = FindFirstObjectByType<PlatformManager>();
        platformRespawn.ResetAllPlatforms();

    }





}

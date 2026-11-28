using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;   // set this manually in Inspector
    public Quaternion rotationalOffset;

    
    
    void LateUpdate()
    {
        
        transform.rotation = player.rotation * rotationalOffset;
        // Keep camera at the same relative position behind the player
        transform.position = player.position + transform.rotation * offset;
    }
}

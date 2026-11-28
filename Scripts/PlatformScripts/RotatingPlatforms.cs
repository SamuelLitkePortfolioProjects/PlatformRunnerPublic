using UnityEngine;

public class RotatingPlatforms : MonoBehaviour
{
    
    public float rotationSpeed = .1f;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed*Time.deltaTime);
    }
}

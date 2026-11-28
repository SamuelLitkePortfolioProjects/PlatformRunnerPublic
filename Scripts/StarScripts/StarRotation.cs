using UnityEngine;

public class StarRotation : MonoBehaviour
{
    
    public float rotationSpeed = .1f;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotationSpeed*Time.deltaTime, rotationSpeed*Time.deltaTime, rotationSpeed*Time.deltaTime);
    }
}

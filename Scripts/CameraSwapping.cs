using UnityEngine;

public class CameraSwapping : MonoBehaviour
{
    public Camera cameraA;
    public Camera cameraB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraA.enabled = true;
        cameraB.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            bool aActive = cameraA.enabled; //this boolean will allow you to switch back and forth

            cameraA.enabled = !aActive;
            cameraB.enabled = aActive;
        }
    }
}

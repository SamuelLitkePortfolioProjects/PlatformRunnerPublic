
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private DisappearingPlatform[] platforms;
    void Start()
    {
        platforms = FindObjectsByType<DisappearingPlatform>(FindObjectsSortMode.None);
    }

    // Update is called once per frame
    public void ResetAllPlatforms()
    {
        foreach (DisappearingPlatform platform in platforms)
        {
            platform.ResetPlatform();
        }
        
    }
}

using UnityEngine;

public class GridSnapper : MonoBehaviour
{
    public float gridSize = 1.5f;
    public float gridSizeYAxis = 1.5f;

    
    public void SnapAll()
    {
        var platforms = FindObjectsByType<DisappearingPlatform>(FindObjectsSortMode.None);

        foreach (var p in platforms)
        {
            Vector3 pos = p.transform.position;

            pos.x = Mathf.Round(pos.x / gridSize) * gridSize;
            pos.y = Mathf.Round(pos.y / gridSizeYAxis) * gridSizeYAxis;
            pos.z = Mathf.Round(pos.z / gridSize) * gridSize;

            p.transform.position = pos;
        }

        
    }
}

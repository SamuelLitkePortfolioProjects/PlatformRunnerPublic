using UnityEngine;

public class EndPlatformScript : MonoBehaviour
{
    public EndLevel EndLevel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EndLevel.TriggerEndLevel();
        }
    }
}

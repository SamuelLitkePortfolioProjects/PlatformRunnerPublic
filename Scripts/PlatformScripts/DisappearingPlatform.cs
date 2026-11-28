
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    public float delay = 1.5f;
    public float warning = 0.5f; // how long before the platform disappears

    private MeshRenderer mesh;
    private Collider col;

    public Material warningColor;

    public Material regularPlatform;
        void Start()
    {
        // Get references to the components we want to disable later
        
        mesh = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the player stepped on the platform
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Disappear());
        }
    }

    private System.Collections.IEnumerator Disappear()
    {
        // Wait for the delay
        
        yield return new WaitForSeconds(delay - warning);
        

        mesh.material = warningColor;

        yield return new WaitForSeconds(0.5f);

        // Turn off visibility and solidity
        mesh.enabled = false;
        col.enabled = false;
    } 
    public void ResetPlatform()
    {
        StopAllCoroutines();
        mesh.enabled = true;
        col.enabled = true;
        mesh.material = regularPlatform;
    }
}


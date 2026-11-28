using UnityEngine;

public class StarScript : MonoBehaviour
{

    private ActualStarManager starManager;
    void Start()
    {
        starManager = FindAnyObjectByType<ActualStarManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            starManager.AddStars(1); //adds to the star count
            Destroy(gameObject); // destroys star
        }
    }
}


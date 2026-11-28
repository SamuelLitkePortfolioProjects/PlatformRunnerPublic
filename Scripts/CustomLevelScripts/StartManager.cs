using UnityEngine;

public class StartManager : MonoBehaviour
{
    
    public GameObject platformTypeSelect;

    public GameObject platformPlaceUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        platformTypeSelect.SetActive(true);
        platformPlaceUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

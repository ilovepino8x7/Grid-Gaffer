using UnityEngine;

public class house : MonoBehaviour
{
    public GameObject pipe;
    public bool happy = false;
    public bool connected = false;
    private int electricityNeeded = 10;
    public int supplied;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pipe != null)
        {
            supplied = pipe.GetComponent<pipe>().energy;
        } 
        checkHappy();
    }
    public void checkHappy()
    {
        if (pipe != null && supplied <= electricityNeeded)
        {
            happy = true;
            Debug.LogWarning("happy!");
        }
    }
}

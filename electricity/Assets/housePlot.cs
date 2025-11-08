using UnityEngine;

public class housePlot : MonoBehaviour
{
    public bool isEmpty = true;
    public logic ls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ls = GameObject.FindWithTag("logos").GetComponent<logic>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnMouseDown()
    {
        
    }
}

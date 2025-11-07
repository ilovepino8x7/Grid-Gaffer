using UnityEngine;

public class housePlot : MonoBehaviour
{
    public bool isEmpty = true;
    private bool hasPipe = false;
    public logic ls;
    public GameObject pipe;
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
        if (ls.mode() == false && !hasPipe)
        {
            Instantiate(pipe, transform.position, Quaternion.identity);
            hasPipe = true;
        }
    }
}

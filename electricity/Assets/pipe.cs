using UnityEngine;

public class pipe : MonoBehaviour
{
    private bool connected = false;
    public int energy;
    public logic ls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ls = GameObject.FindWithTag("logos").GetComponent<logic>();
        //
    }

    // Update is called once per frame
    void Update()
    {
        if (!connected)
        {
            CheckForHouse();
        }
        GameObject[] pipes = GameObject.FindGameObjectsWithTag("pipe");
        energy = (int)(ls.GetElectricity() / pipes.Length);
    }
    void CheckForHouse()
    {
        GameObject[] houses = GameObject.FindGameObjectsWithTag("house");
        foreach (GameObject house in houses)
        {
            float dist = Vector2.Distance(transform.position, house.transform.position);
            if (dist <= 1)
            {
                house.GetComponent<house>().connected = true;
                //house.GetComponent<house>().pipe = transform.gameObject;
                connected = true;
                Debug.LogWarning("Connected");
            }
        }
    }
}

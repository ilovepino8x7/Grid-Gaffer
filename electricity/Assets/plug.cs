using System.Collections.Generic;
using UnityEngine;

public class plug : MonoBehaviour
{
    public List<GameObject> connectedhouses;
    public GameObject selected;
    public int energy;
    public logic ls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ls = GameObject.FindWithTag("logos").GetComponent<logic>();
    }

    // Update is called once per frame
    void Update()
    {

        GameObject[] houses = GameObject.FindGameObjectsWithTag("house");
        if (connectedhouses.Count >= 1)
        {
            energy = (int)(ls.GetElectricity() / connectedhouses.Count);
            //Debug.LogWarning("electricity" + ls.electricity);
            //Debug.LogWarning("total energy" + energy);
        }
    }
    void OnMouseDown()
    {
        if (ls.bgNormal == false)
        {
            if (selected != null)
            {
                if (selected.GetComponent<house>().connected == false)
                {
                    selected.GetComponent<house>().connected = true;
                    connectedhouses.Add(selected);
                    selected = null;
                    Debug.LogWarning("Connected to a house");
                }
            }
            else return;
        }
        else
        {
            Debug.LogWarning("Switch to blueprint!");
        }
    } 
    
}

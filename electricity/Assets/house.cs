using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class house : MonoBehaviour
{
    public bool happy = false;
    public bool connected = false;
    // electricity per house per hour is 1 kilowatt
    private int electricityNeeded = 1;
    private int supplied;
    public plug pl;
    public Color good;
    public Color bad;
    private SpriteRenderer sp;
    public logic ls;
    private bool paying = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        pl = GameObject.FindWithTag("plug").GetComponent<plug>();
        ls = GameObject.FindWithTag("logos").GetComponent<logic>();
    }

    // Update is called once per frame
    void Update()
    {
        checkHappy();
        if (happy)
        {
            sp.color = good;
        }
        else
        {
            sp.color = bad;
        }
        if (!paying && happy)
        {
            paying = true;
            payTaxes(ls.taxRate);
        }
        else if (!happy)
        {
            //lower happiness
        }
    }
    public void checkHappy()
    {
        if (connected)
        {
            supplied = pl.energy;
            if (supplied >= electricityNeeded)
            {
                happy = true;
            }
            else
            {
                happy = false;
            }
        }
        else
        {
            happy = false;
        }
    }
    void OnMouseDown()
    {

        if (!connected)
        {
            Debug.LogWarning("Selected");
            pl.selected = gameObject;
        }
    }
    public IEnumerator payTaxes(int cost)
    {
        yield return new WaitForSeconds(1);
        ls.money += cost;
        paying = false;
    }
}

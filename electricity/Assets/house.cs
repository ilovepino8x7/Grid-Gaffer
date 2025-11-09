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
    private int tolerance;
    private bool selected;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        pl = GameObject.FindWithTag("plug").GetComponent<plug>();
        ls = GameObject.FindWithTag("logos").GetComponent<logic>();
        tolerance = Random.Range(40, 150);
    }

    // Update is called once per frame
    void Update()
    {
        checkHappy();
        if (happy)
        {
            sp.color = good;
        }
        else if (selected && !happy && !connected)
        {
            sp.color = Color.green;
        }
        else
        {
            sp.color = bad;
        }
        if (!paying && happy)
        {
            paying = true;
            StartCoroutine(payTaxes(ls.taxRate));
        }
        
    }
    public void checkHappy()
    {
        if (ls.taxRate > tolerance)
        {
            happy = false;
            if (ls.highTaxes == false)
            {
                ls.highTaxes = true;
                StartCoroutine(ls.displayWarning("Taxes are too high!"));
            }
            return;
        }
        else if (connected)
        {
            supplied = pl.energy;
            if (supplied >= electricityNeeded)
            {
                happy = true;
            }
            else
            {
                happy = false;
                if (ls.NotEnoughElectricity == false)
                {
                    ls.NotEnoughElectricity = true;
                    StartCoroutine(ls.displayWarning("Not Enough Electricity! Import More (open the management menu)."));
                }
            }
        }
        else
        {
            happy = false;
            if (ls.NotConnected == false)
            {
                ls.NotConnected = true;
                StartCoroutine(ls.displayWarning("Houses not connected! Click the desired house and then the power block!"));   
            }
        }
    }
    void OnMouseDown()
    {

        if (!connected)
        {
            selected = true;
            pl.selected = gameObject;
        }
    }
    public IEnumerator payTaxes(int cost)
    {
        yield return new WaitForSeconds(1);
        ls.AddMoney(ls.taxRate);
        paying = false;
    }
}

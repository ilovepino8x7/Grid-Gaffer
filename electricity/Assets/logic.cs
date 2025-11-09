using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class logic : MonoBehaviour
{
    [HideInInspector]
    public int money;
    public GameObject cam;
    public Sprite normal;
    public Sprite blueprint;
    public GameObject bg;
    public GameObject[] housePlots;
    public GameObject house;
    private int plot;
    public int houseNum;
    [HideInInspector]
    public bool bgNormal = true;
    [HideInInspector]
    private int electricity = 0;
    private int import = 0;
    public GameObject menu;
    public TMP_Text taxText;
    [HideInInspector]
    public int taxRate;
    public TMP_Text importText;
    private int energyNeeded;
    public TMP_Text energyReq;
    public TMP_Text energySupplied;
    // add the money and happiness and calculations;
    public TMP_Text moneyText;
    public TMP_Text happinessText;
    private int happiness;
    public Image happy;
    public Sprite good;
    public Sprite mid;
    public Sprite bad;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GameObject.FindWithTag("MainCamera");
        menu.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            toggleBgMode();
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            choosePlot();
        }
        if (bgNormal)
        {
            bg.GetComponent<SpriteRenderer>().sprite = normal;
        }
        else
        {
            bg.GetComponent<SpriteRenderer>().sprite = blueprint;
        }
        taxText.text = "Current Rate: " + taxRate.ToString() + "p / kWh";
        importText.text = "Current Import per Hour: " + import.ToString() + "kW";
        GameObject[] houses = GameObject.FindGameObjectsWithTag("house");
        energyNeeded = houses.Length;
        energyReq.text = "Energy Needed: " + energyNeeded.ToString() + "kW";
        energySupplied.text = "Energy Supplied: " + electricity.ToString() + "kW";
        if (money / 100 >= 1)
        {
            moneyText.text = "Money: £" + (money / 100).ToString();
        }
        else
        {
            moneyText.text = "Money: " + money.ToString() + "p";
        }
        if (houses.Length >= 1)
        {
            CalculateHappiness();
        }
        else
        {
            happiness = 100;
        }
        happinessText.text = "Happiness: " + happiness.ToString() + " %";
        if (happiness >= 71)
        {
            happy.sprite = good;
        }
        else if (happiness >= 41)
        {
            happy.sprite = mid;
        }
        else
        {
            happy.sprite = bad;
        }
    }
    public int getMoney()
    {
        return money;
    }
    public void switchToTown()
    {
        cam.transform.position = new Vector3(19, 0, -10);
    }
    public void switchToGrid()
    {
        cam.transform.position = new Vector3(0, 0, -10);
    }
    public void toggleBgMode()
    {
        bgNormal = !bgNormal;
    }
    public void choosePlot()
    {
        for (int i = 0; i < 200; i++)
        {
            plot = Random.Range(0, 177);
            if (housePlots[plot].GetComponent<housePlot>().isEmpty == true)
            {
                housePlots[plot].GetComponent<housePlot>().isEmpty = false;
                Instantiate(house, housePlots[plot].transform.position, Quaternion.identity);
                return;
            }
        }
    }
    public bool mode()
    {
        return bgNormal;
    }
    public void OpenMenu()
    {
        menu.SetActive(true);
    }
    public void CloseMenu()
    {
        menu.SetActive(false);
    }
    public void increaseImport()
    {
        electricity += 1;
        import++;
    }
    public void deacreaseImport()
    {
        electricity -= 1;
        import--;
    }
    public void increaseTax()
    {
        taxRate += 5;
    }
    public void deacreaseTax()
    {
        taxRate -= 5;
    }
    public int GetElectricity()
    {
        return electricity;
    }
    private void CalculateHappiness()
    {
        GameObject[] houses = GameObject.FindGameObjectsWithTag("house");
        int happycount = 0;
        foreach (GameObject house in houses)
        {
            if (house.GetComponent<house>().happy)
            {
                happycount++;
            }
        }
        happiness = (int)(((float)happycount / houses.Length) * 100);
        
    }
}

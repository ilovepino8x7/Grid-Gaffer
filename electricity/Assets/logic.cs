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
    public int electricity = 0;
    private int import = 0;
    public GameObject menu;
    public TMP_Text taxText;
    private int taxRate;
    public TMP_Text importText;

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
        taxText.text = "Current Rate: " + taxRate + "p / kWh";
        importText.text = "Current Import per Hour: " + import + "kW";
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
}

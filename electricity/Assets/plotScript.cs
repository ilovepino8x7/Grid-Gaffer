using UnityEngine;

public class plotScript : MonoBehaviour
{
    public Color start = Color.clear;
    public Color highlight;
    private SpriteRenderer sp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        sp.color = start;
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnMouseEnter()
    {
        sp.color = highlight;
    }
    void OnMouseExit()
    {
        sp.color = start;
    }
    
}

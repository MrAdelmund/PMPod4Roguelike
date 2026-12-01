using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FlashingText : MonoBehaviour
{
    private float timer = 0;
    public float switchTime = 0.1f;
    public Color normal;
    public Color flash;
    public bool critHit;
    public Color crit;
    public Color critFlash;
    private Color color;
    private Color flashingColor;

    // Start is called before the first frame update
    void Start()
    {
        if (critHit) 
        {
            GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1);
            color = crit;
            flashingColor = critFlash;
        }
        else
        {
            GetComponent<RectTransform>().localScale = new Vector3(0.1f, 0.1f, 1);
            color = normal;
            flashingColor = flash;
        }
        timer = Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
            if (timer > switchTime && GetComponent<TextMeshProUGUI>().color == color)
            {
                GetComponent<TextMeshProUGUI>().color = flashingColor;
                timer = 0;
            }
            else if (timer > switchTime)
            {
                GetComponent<TextMeshProUGUI>().color = color;
                timer = 0;
            }
    }
}

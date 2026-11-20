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

    // Start is called before the first frame update
    void Start()
    {
        timer = Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > switchTime && GetComponent<TextMeshProUGUI>().color == normal)
        {
            GetComponent<TextMeshProUGUI>().color = flash;
            timer = 0;
        }
        else if (timer > switchTime)
        {
            GetComponent<TextMeshProUGUI>().color = normal;
            timer = 0;
        }


    }
}

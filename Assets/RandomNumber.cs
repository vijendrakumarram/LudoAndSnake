using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomNumber : MonoBehaviour
{
    public int start_number, end_number;
    public string extra_text;
    public Text textobj;
    // Start is called before the first frame update
    void Start()
    {
        ShowRandom();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void ShowRandom()
    {
        textobj.text = Random.Range(start_number, end_number).ToString("N0") + " "+extra_text;
        Invoke("ShowRandom", 10.0f);
    }
}

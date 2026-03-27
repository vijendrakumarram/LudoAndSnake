using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeTextColor : MonoBehaviour
{
    public Text textobject;
    public Toggle Main;
   
    // Start is called before the first frame update
    void Start()
    {
        ChangeHomeTextColor("#20006A");
        Main.isOn = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeHomeTextColor(string color_code)
    {
        Color customColor;
        ColorUtility.TryParseHtmlString(color_code, out customColor); // Orange color
        textobject.color = customColor;
    }
}

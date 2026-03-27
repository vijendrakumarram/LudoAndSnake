using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocaleSelector : MonoBehaviour
{
    private bool active = false;

    private void Start()
    {
        int ID = PlayerPrefs.GetInt("Local_key", 1);
        ChangeLocale(ID);
    }
    public void ChangeLocale(int localeID)
    {
       
        PlayerPrefs.SetInt("Local_key", localeID);
        StartCoroutine(SetLocale(localeID));
    }

    IEnumerator SetLocale(int localeID)
    {
     
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeID];
        Debug.Log("Lamguage Changed"+ localeID);
    }
}

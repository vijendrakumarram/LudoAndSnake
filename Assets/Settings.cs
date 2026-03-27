using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public int ID;
    public GameObject English, Bengali, Hindi, Marathi, Tamil;
    public Toggle Sound, Music, Vibration;
    public AudioSource Backgroundmusic;

    // Start is called before the first frame update
    void Start()
    {
      
        if (PlayerPrefs.GetInt("SoundEnabled") == 1)
        {
            Sound.isOn = true;
        }
        else
        {
            Sound.isOn = false;
        }
        if (PlayerPrefs.GetInt("MusicEnabled") == 1)
        {
            Music.isOn = true;
        }
        else
        {
            Music.isOn = false;
        }
        if (PlayerPrefs.GetInt("VibEnabled") == 1)
        {
            Vibration.isOn = true;
        }
        else
        {
            Vibration.isOn = false;
        }

        ID = PlayerPrefs.GetInt("Local_key", 1);
        ToggleLanguage(ID);

        // Set the toggle state based on saved preferences
        Music.isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        UpdateMusicState();

        // Add listener for the Music toggle
        Music.onValueChanged.AddListener(delegate { ToggleMusic(); });
    }
    void ToggleSound()
    {
        PlayerPrefs.SetInt("SoundEnabled", Sound.isOn ? 1 : 0);
    }
    void ToggleVib()
    {
        PlayerPrefs.SetInt("VibEnabled", Vibration.isOn ? 1 : 0);
    }
    void ToggleMusic()
    {
        PlayerPrefs.SetInt("MusicEnabled", Music.isOn ? 1 : 0);
        UpdateMusicState();
    }

    void UpdateMusicState()
    {
        if (Music.isOn)
        {
            Backgroundmusic.Play();
        }
        else
        {
            Backgroundmusic.Pause();
        }
    }

    void ToggleLanguage(int id)
    {
        Bengali.SetActive(id == 1 || Bengali.activeSelf);
        English.SetActive(id == 0 || English.activeSelf);
        Hindi.SetActive(id == 2 || Hindi.activeSelf);
        Marathi.SetActive(id == 3 || Marathi.activeSelf);
        Tamil.SetActive(id == 4 || Tamil.activeSelf);
    }
}

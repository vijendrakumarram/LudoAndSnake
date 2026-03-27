using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public AudioMixer audioMixer;

    // Function to turn on all sounds
    public void TurnOnAllSounds()
    {
        audioMixer.SetFloat("Volume", 0f); // Set volume to 0 dB (maximum)
    }

    // Function to turn off all sounds
    public void TurnOffAllSounds()
    {
        audioMixer.SetFloat("Volume", -80f); // Set volume to -80 dB (minimum, effectively muted)
    }
}

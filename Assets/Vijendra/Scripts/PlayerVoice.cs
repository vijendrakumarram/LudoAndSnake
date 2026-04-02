using UnityEngine;
using Photon.Pun;
using Photon.Voice.PUN;
using Photon.Voice.Unity;

public class PlayerVoice : MonoBehaviour
{
    private Recorder recorder;
    private bool initialized = false;

    void Awake()
    {
        VoiceManager.OnVoiceEnabled += ToggleMic;
    }

    void Update()
    {
        if (!initialized && GetComponent<PhotonView>().IsMine)
        {
            PhotonVoiceView voiceView = GetComponent<PhotonVoiceView>();

            if (voiceView != null && voiceView.RecorderInUse != null)
            {
                recorder = voiceView.RecorderInUse;

                recorder.TransmitEnabled = false; // mic OFF default
                recorder.RecordingEnabled = true; // 🔥 IMPORTANT

                initialized = true;

                Debug.Log("Mic Initialized OFF");
            }
        }
    }

    private void OnDestroy()
    {
        VoiceManager.OnVoiceEnabled -= ToggleMic;
    }

    private void ToggleMic(bool enable)
    {
        if (recorder == null) return;

        if (enable)
        {
            recorder.RecordingEnabled = true;
            recorder.TransmitEnabled = true;
        }
        else
        {
            recorder.TransmitEnabled = false;
            recorder.RecordingEnabled = false;
        }

        Debug.Log("Mic state changed: " + enable);
    }
}
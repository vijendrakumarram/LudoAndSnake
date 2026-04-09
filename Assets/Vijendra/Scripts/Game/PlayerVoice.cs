using UnityEngine;
using Photon.Pun;
using Photon.Voice.PUN;
using Photon.Voice.Unity;
using System.Collections;

public class PlayerVoice : MonoBehaviour
{
    private Recorder recorder;
    private PhotonView photonView;

    void Awake()
    {
        photonView = GetComponent<PhotonView>();

        if (photonView.IsMine)
        {
            VoiceManager.OnVoiceEnabled += ToggleMic;
            StartCoroutine(InitRecorder());
        }
    }

    IEnumerator InitRecorder()
    {
        PhotonVoiceView voiceView = GetComponent<PhotonVoiceView>();

        while (voiceView == null || voiceView.RecorderInUse == null)
        {
            yield return null;
            voiceView = GetComponent<PhotonVoiceView>();
        }

        recorder = voiceView.RecorderInUse;

        recorder.TransmitEnabled = false;
        recorder.RecordingEnabled = false;

        Debug.Log("Voice Ready (Local Player)");
    }

    void OnDestroy()
    {
        if (photonView.IsMine)
            VoiceManager.OnVoiceEnabled -= ToggleMic;
    }

    void ToggleMic(bool enable)
    {
        if (!photonView.IsMine) return;
        if (recorder == null) return;

        recorder.RecordingEnabled = enable;
        recorder.TransmitEnabled = enable;

        Debug.Log("Mic: " + enable);
    }
}
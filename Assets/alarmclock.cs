using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AlarmClock : MonoBehaviour
{
    private AudioSource alarmAudio;
    private bool isRinging = true;

    void Start()
    {
        alarmAudio = GetComponent<AudioSource>();

        // Start the alarm
        alarmAudio.loop = true;
        alarmAudio.Play();
    }

    public void TurnOffAlarm()
    {
        if (isRinging)
        {
            alarmAudio.Stop();
            isRinging = false;

            Debug.Log("VR Alarm stopped!");
        }
    }
}
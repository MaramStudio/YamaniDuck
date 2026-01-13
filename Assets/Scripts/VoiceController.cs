using UnityEngine;
using UnityEngine.UI;

public class VoiceController : MonoBehaviour
{
    [Header("Voice Settings")]
    public float detectionThreshold = 0.12f;
    public float silenceTime = 0.15f;
    public float maxInterval = 0.6f;

    [Header("Aim Settings")]
    public RectTransform cursorImage;
    public Camera mainCamera;
    public Transform pointTransform;

    private AudioClip micClip;
    private string micName;
    private const int sampleSize = 128;
    private int sampleRate = 44100;

    private float lastSoundTime;
    private int soundCount;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

#if UNITY_ANDROID
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Application.RequestUserAuthorization(UserAuthorization.Microphone);
        }
#endif

        InitMicrophone();
    }

    void InitMicrophone()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected!");
            return;
        }

        micName = Microphone.devices[0];
        Debug.Log("Using Mic: " + micName);

        // جلب Sample Rate المدعوم
        int minFreq, maxFreq;
        Microphone.GetDeviceCaps(micName, out minFreq, out maxFreq);

        if (minFreq == 0 && maxFreq == 0)
            sampleRate = 44100;
        else
            sampleRate = Mathf.Clamp(44100, minFreq, maxFreq);

        micClip = Microphone.Start(micName, true, 1, sampleRate);
    }

    void Update()
    {
        if (micClip == null || !Microphone.IsRecording(micName))
            return;

        int micPos = Microphone.GetPosition(micName);
        if (micPos < sampleSize)
            return;

        float[] samples = new float[sampleSize];
        micClip.GetData(samples, micPos - sampleSize);

        float level = 0f;
        for (int i = 0; i < sampleSize; i++)
            level += Mathf.Abs(samples[i]);

        level /= sampleSize;

#if UNITY_EDITOR
        Debug.Log("Mic Level: " + level);
#endif

        if (level > detectionThreshold)
        {
            if (Time.time - lastSoundTime > silenceTime)
                soundCount++;

            lastSoundTime = Time.time;
        }

        if (SayTriggerWord())
            Shoot();

        // زر اختبار
        if (Input.GetKeyDown(KeyCode.Space))
            Shoot();
    }

    bool SayTriggerWord()
    {
        if (soundCount >= 2 && Time.time - lastSoundTime < maxInterval)
        {
            soundCount = 0;
            return true;
        }

        if (Time.time - lastSoundTime > maxInterval)
            soundCount = 0;

        return false;
    }

    void Shoot()
    {
        if (pointTransform == null) return;

        GameObject[] ducks = GameObject.FindGameObjectsWithTag("Duck");
        if (ducks.Length == 0) return;

        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject duck in ducks)
        {
            float dist = Vector3.Distance(pointTransform.position, duck.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = duck;
            }
        }

        if (closest == null) return;

        Vector3 duckPos = closest.transform.position;
        pointTransform.position = duckPos;

        if (cursorImage != null)
            cursorImage.position = mainCamera.WorldToScreenPoint(duckPos);

        Duck duckScript = closest.GetComponent<Duck>();
        if (duckScript != null)
            duckScript.Die(KillType.Voice);
    }

    void OnDisable()
    {
        if (Microphone.IsRecording(micName))
            Microphone.End(micName);
    }
}

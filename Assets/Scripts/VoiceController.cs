using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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
    private string micDevice = null; // 👈 مهم جدًا

    private const int sampleSize = 128;
    private int sampleRate = 16000;

    private float lastSoundTime;
    private int soundCount;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

#if UNITY_ANDROID
        StartCoroutine(RequestAndroidMic());
#else
        InitMicrophone();
#endif
    }

#if UNITY_ANDROID
    IEnumerator RequestAndroidMic()
    {
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Application.RequestUserAuthorization(UserAuthorization.Microphone);
            yield return new WaitUntil(() => Application.HasUserAuthorization(UserAuthorization.Microphone));
        }

        InitMicrophone();
    }
#endif

    void InitMicrophone()
    {
        // 🧠 ويندوز: استخدم المايك الافتراضي فقط
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        micDevice = null;
#else
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected!");
            return;
        }
        micDevice = Microphone.devices[0];
#endif

        StartCoroutine(StartMic());
    }

    IEnumerator StartMic()
    {
        if (Microphone.IsRecording(micDevice))
            Microphone.End(micDevice);

        micClip = Microphone.Start(micDevice, true, 5, sampleRate);

        yield return new WaitUntil(() => Microphone.GetPosition(micDevice) > 0);

        Debug.Log("🎙 Microphone started (default system mic)");
    }

    void Update()
    {
        if (micClip == null || !Microphone.IsRecording(micDevice))
            return;

        int micPos = Microphone.GetPosition(micDevice);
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

        if (CheckTrigger())
            Shoot();

        if (Input.GetKeyDown(KeyCode.Space))
            Shoot();
    }

    bool CheckTrigger()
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
        if (Microphone.IsRecording(micDevice))
            Microphone.End(micDevice);
    }
}
